using API.DTO.Response;
using API.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace WebApp.Pages.Homepage
{
    public class IndexModel : PageModel
    {
        private readonly HttpClient _httpClient;

        public IndexModel( HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri("https://localhost:7186"); // Replace with your API base URL

        }

        public List<BookResponse> Books { get; set; } = new List<BookResponse>();
        public List<BookResponse> NewBooks { get; set; } = new List<BookResponse>();
        public List<CategoryResponse> Categories { get; set; } = new List<CategoryResponse>();
        public string? UserId { get; set; }

        public async Task OnGetAsync()
        {
            UserId = HttpContext.Session.GetString("userId");

            // 1. Start all API calls at the same time
            var booksTask = _httpClient.GetAsync("api/books/approved");
            var newBooksTask = _httpClient.GetAsync("api/books/new");
            var categoriesTask = _httpClient.GetAsync("api/categories");

            // 2. Wait for all of them to finish
            await Task.WhenAll(booksTask, newBooksTask, categoriesTask);

            // 3. Parse the results
            var booksResponse = booksTask.Result;
            if (booksResponse.IsSuccessStatusCode)
                Books = await booksResponse.Content.ReadFromJsonAsync<List<BookResponse>>() ?? new();

            var newBooksResponse = newBooksTask.Result;
            if (newBooksResponse.IsSuccessStatusCode)
                NewBooks = await newBooksResponse.Content.ReadFromJsonAsync<List<BookResponse>>() ?? new();

            var categoriesResponse = categoriesTask.Result;
            if (categoriesResponse.IsSuccessStatusCode)
                Categories = await categoriesResponse.Content.ReadFromJsonAsync<List<CategoryResponse>>() ?? new();
        }
    }
}
