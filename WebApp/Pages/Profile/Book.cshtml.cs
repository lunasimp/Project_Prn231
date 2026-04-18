using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;
using System.Text.Json;

namespace WebApp.Pages.Profile
{
    public class BookModel : PageModel
    {
        private readonly PRN221_Project_1Context context;
        private readonly IHttpClientFactory _clientFactory;

        public BookModel(PRN221_Project_1Context context, IHttpClientFactory clientFactory)
        {
            this.context = context;
            _clientFactory = clientFactory;
        }

        public List<Category> Categories { get; set; } = new List<Category>();
        public User user { get; set; } = default!;

        [BindProperty]
        public API.Models.Book Book { get; set; } = default!;

        // 1. Bind the checkboxes directly!
        [BindProperty]
        public List<int> SelectedCategories { get; set; } = new List<int>();
        public string? UserId { get; set; }

        public IActionResult OnGet()
        {
            
            var userIdStr = HttpContext.Session.GetString("userId");

            // 2. Prevent crashes if the user is not logged in
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToPage("/Login/Index");
            }

            Categories = context.Categories.ToList();
            user = context.Users.FirstOrDefault(x => x.UserId == int.Parse(userIdStr));

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // 1. Assign to the PROPERTY (UserId), not a local variable
            UserId = HttpContext.Session.GetString("userId");

            if (string.IsNullOrEmpty(UserId))
            {
                return RedirectToPage("/Login/Index");
            }

            // 2. Re-populate the User object so the Sidebar (@if Model.user.RoleId == 0) doesn't crash!
            user = context.Users.FirstOrDefault(x => x.UserId == int.Parse(UserId));

            var requestData = new
            {
                Title = Book.Title,
                Img = Book.Img,
                Detail = Book.Detail,
                AuthorName = Book.AuthorName,
                UserId = UserId,
                Categories = SelectedCategories
            };

            var client = _clientFactory.CreateClient();
            var json = JsonSerializer.Serialize(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("https://localhost:7186/api/books", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Homepage/Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi tạo sách mới.");

                // Re-fetch categories because the page is reloading
                Categories = context.Categories.ToList();
                return Page();
            }
        }
    }
}