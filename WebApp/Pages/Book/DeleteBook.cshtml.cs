using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WebApp.Pages.Book
{
    public class DeleteBookModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public DeleteBookModel(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7186");
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"/api/books/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToPage("/Book/ManageBook");
            }
            else
            {
                return NotFound();
            }
        }
    }
}
