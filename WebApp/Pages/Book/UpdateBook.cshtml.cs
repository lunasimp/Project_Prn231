using API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace WebApp.Pages.Book
{
    public class UpdateModel : PageModel
    {
        private readonly PRN221_Project_1Context context;
        private readonly IHttpClientFactory _clientFactory;

        public UpdateModel(PRN221_Project_1Context context, IHttpClientFactory clientFactory)
        {
            this.context = context;
            _clientFactory = clientFactory;
        }

        public List<Category> Categories { get; set; } = new List<Category>();
        public List<int> CategoriesInBook { get; set; } = new List<int>();

        [BindProperty]
        public API.Models.Book Book { get; set; } = default!;
        public string? UserId { get; set; } = default!;
        public User user { get; set; }

        public void OnGet(int id)
        {
            Categories = context.Categories.ToList();
            UserId = HttpContext.Session.GetString("userId");
            if (!string.IsNullOrEmpty(UserId))
            {
                user = context.Users.FirstOrDefault(x => x.UserId == int.Parse(UserId));
            }
                var exist = context.Books.Find(id);

            if (exist != null)
            {
                CategoriesInBook = context.CategoryInBooks
                    .Where(x => x.BookId == exist.BookId)
                    .Select(x => x.CateId)
                    .ToList();

                Book = exist;
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var selectedCategoryIds = Request.Form["category"].Select(int.Parse).ToList();
            var selectedCategories = context.Categories
                                           .Where(c => selectedCategoryIds.Contains(c.CateId))
                                           .Select(x => x.CateId)
                                           .ToList();

            var categoryInBook = context.CategoryInBooks
                 .Where(x => x.BookId == Book.BookId)
                 .Select(x => x.CateId)
                 .ToList();

            Book.Status = "Updating";
            Book.Approve = "Pending";

            var client = _clientFactory.CreateClient();
            client.BaseAddress = new Uri("https://localhost:7186/");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var bookData = new
            {
                bookId = Book.BookId,
                title = Book.Title,
                img = Book.Img,
                authorName = Book.AuthorName,
                detail = Book.Detail,
                status = Book.Status,
                approve = Book.Approve,
                userId = HttpContext.Session.GetString("userId")
            };

            var bookJson = JsonSerializer.Serialize(bookData);
            var content = new StringContent(bookJson, Encoding.UTF8, "application/json");

            var response = await client.PutAsync("api/books", content);

            if (response.IsSuccessStatusCode)
            {
                // Xử lý CategoriesInBooks
                foreach (var category in selectedCategories)
                {
                    if (!CategoriesInBook.Contains(category))
                    {
                        context.CategoryInBooks.Add(new CategoryInBook
                        {
                            CateId = category,
                            BookId = Book.BookId,
                        });
                    }
                }

                var categoriesToRemove = CategoriesInBook.Except(selectedCategories).ToList();
                if (categoriesToRemove.Any())
                {
                    var itemsToRemove = context.CategoryInBooks
                        .Where(cib => categoriesToRemove.Contains(cib.CateId) && cib.BookId == Book.BookId)
                        .ToList();
                    context.CategoryInBooks.RemoveRange(itemsToRemove);
                }

                context.SaveChanges();
                return RedirectToPage("/Book/ManageBook");
            }

            ModelState.AddModelError(string.Empty, "Failed to update book via API.");
            return Page();
        }
    }
}
