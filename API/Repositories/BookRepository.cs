using API.Models;
using API.DAO;
using API.Repositories.IRepositories;
using API.DAO.IDAO;
using API.DTO.Response;
using API.DTO.Request;

namespace API.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly IBookDao _bookDao;

        public BookRepository(IBookDao bookDao)
        {
            _bookDao = bookDao;
        }

        public List<BookResponse> GetApprovedBooks()
        {
            var books = _bookDao.GetApprovedBooks();
            return books.Select(b => new BookResponse
            {
                BookId = b.BookId,
                Title = b.Title,
                Img = b.Img,
                Status = b.Status,
                View = b.Views,
                PublishDate = b.PublishDate
            }).ToList();
        }

        public List<BookResponse> GetNewBooksWithLatestChapters()
        {
            var books = _bookDao.GetNewBooks();
            var latestChapters = _bookDao.GetLatestChapters(books);

            return books.Select(b => new BookResponse
            {
                BookId = b.BookId,
                Title = b.Title,
                Img = b.Img,
                Status = b.Status,
                PublishDate = b.PublishDate,
                View = b.Views,
                LatestChapter = new LatestChapterResponse
                {
                    ChapterId = latestChapters[b.BookId].ChapterId,
                    NumberChapter = latestChapters[b.BookId].NumberChapter
                }
            }).ToList();
        }

        public List<CategoryResponse> GetCategories()
        {
            var categories = _bookDao.GetCategories();
            return categories.Select(c => new CategoryResponse
            {
                CateId = c.CateId,
                Name = c.Name
            }).ToList();
        }
        public List<BookResponse> GetBooksByCategory(int categoryId)
        {
            var books = _bookDao.GetBooksByCategory(categoryId);
            return books.Select(b => new BookResponse
            {
                BookId = b.BookId,
                Title = b.Title,
                Img = b.Img,
                Status = b.Status,
                View = b.Views,

            }).ToList();
        }
        public bool CategoryExists(int categoryId)
        {
            return _bookDao.CategoryExists(categoryId);
        }
        public List<BookResponse> SearchBooks(string keyword)
        {
            var books = _bookDao.SearchBooks(keyword);
            return books.Select(b => new BookResponse
            {
                BookId = b.BookId,
                Title = b.Title,
                Img = b.Img,
                View = b.Views,

                Status = b.Status
            }).ToList();
        }
        public BookDetailResponse GetBookDetailById(int id)
        {
            var book = _bookDao.GetBookById(id);
            if (book == null)
            {
                return null;
            }

            var rates = _bookDao.GetRatesByBookId(id);
            var rateList = rates.Select(r => r.Point).ToList();
            var rateTime = rateList.Count;
            var ratePoint = 0;
            foreach (var rate in rateList)
            {
                ratePoint += rate;
            }
            if (rateList.Count > 0)
            {
                ratePoint = ratePoint / rateTime;
            }
            else
            {
                ratePoint = 0;
            }
            //var ratePoint = rateTime > 0 ? rateList.Sum() / rateTime : 0;

            return new BookDetailResponse
            {
                BookId = book.BookId,
                Title = book.Title,
                Img = book.Img,
                Detail = book.Detail,
                Status = book.Status,
                View = book.Views,

                Chapters = book.Chapters.Select(c => new ChapterResponse
                {
                    ChapterId = c.ChapterId,
                    NumberChapter = c.NumberChapter,
                    ChapterName = c.ChapterName
                }).ToList(),
                RatePoint = ratePoint,
                RateTime = rateTime
            };
        }

        public void RateBook(int point, int bookId, int userId)
        {
            _bookDao.RateBook(point, bookId, userId);
        }
        public void CreateBook(CreateBoookRequest request)
        {
            var book = new Book
            {
                AuthorName = request.AuthorName,
                Title = request.Title,
                Detail = request.Detail,
                Img = request.Img,
                UserId = request.UserId,
                PublishDate = DateTime.Now,
                Status = "Updating",
                Approve = "Pending"
            };
            _bookDao.CreateBook(book);
            if (request.CategoryIds.Any())
            {
                var categoryInBooks = request.CategoryIds.Select(cateId => new CategoryInBook
                {
                    BookId = book.BookId, // ID của sách vừa tạo
                    CateId = cateId
                }).ToList();

                _bookDao.AddCategoryInBooks(categoryInBooks); // Hàm này cần thêm trong IBookDao
            }

        }
        public void DeleteBook(int bookId)
        {
            var book = _bookDao.GetBookById(bookId);



            _bookDao.DeleteBook(bookId);

            // Cập nhật trạng thái của sách thành "Delete"
            book.Status = "Delete";
            _bookDao.UpdateBook(book);
        }


        public void UpdateBook(UpdateBookRequest request)
        {
            var book = _bookDao.GetBookById(request.BookId);
            if (book == null) return;
            book.Title = request.Title;
            book.AuthorName = request.AuthorName;
            book.Img = request.Img;
            book.Detail = request.Detail;
            _bookDao.UpdateBook(book);
            if (request.CategoryIds.Any())
            {
                // Xóa các CategoryInBooks cũ của sách này
                _bookDao.DeleteCategoryInBooksByBookId(book.BookId);

                // Thêm các CategoryInBooks mới
                var categoryInBooks = request.CategoryIds.Select(cateId => new CategoryInBook
                {
                    BookId = book.BookId,
                    CateId = cateId
                }).ToList();

                _bookDao.AddCategoryInBooks(categoryInBooks);
            }
        }

    }
}