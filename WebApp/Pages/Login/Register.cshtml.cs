using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace WebApp.Pages.Login
{
    public class RegisterModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RegisterModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty]
        public User UserModel { get; set; } = default!;

        [BindProperty]
        public string ConfirmPassword { get; set; } = default!;

        [BindProperty]
        public string Email { get; set; } = default!;

        [BindProperty]
        public string Phone { get; set; } = default!;

        [BindProperty]
        public string Address { get; set; } = default!;

        public string Message { get; set; } = string.Empty;

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            var httpClient = _httpClientFactory.CreateClient();

            var requestBody = new
            {
                UserName = UserModel.UserName,
                Password = UserModel.Password,
                ConfirmPassword = ConfirmPassword,
                Email = Email,
                Phone = Phone,
                Address = Address
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync("https://localhost:7186/api/Auth/register", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                
                try
                {
                    // Parse JSON để lấy error messages
                    var errorResponse = JsonSerializer.Deserialize<JsonElement>(errorContent);
                    
                    // Kiểm tra xem có errors object không
                    if (errorResponse.TryGetProperty("errors", out JsonElement errors))
                    {
                        var errorMessages = new List<string>();
                        
                        // Duyệt qua tất cả các errors
                        foreach (var error in errors.EnumerateObject())
                        {
                            // Mỗi error có thể có nhiều messages (là array)
                            if (error.Value.ValueKind == JsonValueKind.Array)
                            {
                                foreach (var msg in error.Value.EnumerateArray())
                                {
                                    errorMessages.Add(msg.GetString());
                                }
                            }
                        }
                        
                        // Hiển thị tất cả error messages, mỗi cái trên 1 dòng
                        Message = string.Join("\n", errorMessages);
                    }
                    else
                    {
                        // Nếu không có errors object, lấy message từ response
                        Message = errorContent.Trim('"');
                    }
                }
                catch
                {
                    // Nếu parse lỗi, hiển thị message gốc
                    Message = errorContent.Trim('"');
                }
                
                return Page();
            }

            var responseData = JsonSerializer.Deserialize<RegisterResponse>(await response.Content.ReadAsStringAsync(), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            // Lưu token và userId vào session
            HttpContext.Session.SetString("userId", responseData.UserId.ToString());
            HttpContext.Session.SetString("token", responseData.Token);
            return RedirectToPage("/Homepage/Index");
        }

        private class RegisterResponse
        {
            public int UserId { get; set; }
            public string Token { get; set; }
            public string Message { get; set; }
        }
    }
}
