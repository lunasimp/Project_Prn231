using API.DTO.Request;
using API.DTO.Response;
using API.Models;

namespace API.Repositories.IRepositories
{
    public interface IBookRepository
    {
        List<BookResponse> GetApprovedBooks();
        List<BookResponse> GetNewBooksWithLatestChapters();
        List<CategoryResponse> GetCategories();
        List<BookResponse> GetBooksByCategory(int categoryId);
        bool CategoryExists(int categoryId);
        List<BookResponse> SearchBooks(string keyword);
        BookDetailResponse GetBookDetailById(int id);
        void RateBook(int point, int bookId, int userId);
        void UpdateBook(UpdateBookRequest request);
        void CreateBook(CreateBoookRequest book);
        void DeleteBook(int bookId);
    }
}