using API.DTO.Request;
using API.DTO.Response;
using API.Models;
using API.Repositories;
using API.Repositories.IRepositories;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _bookRepository;
        private readonly IUserRepository _userRepository;
        private readonly PRN221_Project_1Context _context;
        private readonly IMapper _mapper;

        public BooksController(IBookRepository bookRepository, IUserRepository userRepository, PRN221_Project_1Context context, IMapper mapper)
        {
            _bookRepository = bookRepository;
            _userRepository = userRepository;
            _context = context;
            _mapper = mapper;
        }
        [HttpGet("approved")]
        public IActionResult GetApprovedBooks()
        {
            var books = _bookRepository.GetApprovedBooks();
            return Ok(books);
        }

        [HttpGet("new")]
        public IActionResult GetNewBooks()
        {
            var newBooks = _bookRepository.GetNewBooksWithLatestChapters();
            return Ok(newBooks);
        }

        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            var categories = _bookRepository.GetCategories();
            return Ok(categories);
        }
        [HttpGet("category/{id}")]
        public IActionResult GetBooksByCategory(int id)
        {
            if (!_bookRepository.CategoryExists(id))
            {
                return NotFound();
            }

            var books = _bookRepository.GetBooksByCategory(id);
            return Ok(books);
        }
        [HttpGet("search")]
        public IActionResult SearchBooks([FromQuery] string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
            {
                return BadRequest("Keyword is required");
            }

            var books = _bookRepository.SearchBooks(keyword);
            return Ok(books);
        }

        [HttpGet("{id}")]
        [EnableQuery]
        public IActionResult GetBookDetail(int id)
        {
            var book = _bookRepository.GetBookDetailById(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }

        [HttpGet("rate")]
        public void RateBook([FromQuery] int point, [FromQuery] int bookId, [FromQuery] int userId)
        {
            _bookRepository.RateBook(point, bookId, userId);
        }
        // POST: /Book/UpdateApproveStatus
        [HttpPost("UpdateApproveStatus")]
        public IActionResult UpdateApproveStatus(UpdateApproveStatusRequest updateApproveStatusRequest)
        {
            try
            {
                var book = _context.Books.FirstOrDefault(b => b.BookId == updateApproveStatusRequest.BookId);
                if (book == null)
                {
                    return BadRequest("Book not found");

                }

                var originalStatus = book.Approve;
                if (!IsValidStatus(updateApproveStatusRequest.Status))
                {
                    return BadRequest("Invalid status");

                }

                book.Approve = updateApproveStatusRequest.Status;
                _context.Update(book);
                _context.SaveChanges();

                return Ok();
            }
            catch (Exception ex)
            {

                return BadRequest("Ex: " + ex);
            }
        }
        private bool IsValidStatus(string status)
        {
            var validStatuses = new[] { "Pending", "Approved", "Rejected" };
            return validStatuses.Contains(status);
        }
        [HttpPost("increment-view/{bookId}")]
        public async Task<IActionResult> IncrementViewCount(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                return NotFound(new { message = "Book not found" });
            }

            book.Views += 1;
            await _context.SaveChangesAsync();

            return Ok(new { message = "View count incremented", viewCount = book.Views });
        }
        [HttpPost]
        [Authorize]
        public IActionResult CreateBook([FromBody] CreateBoookRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _bookRepository.CreateBook(request);
            return Ok(new { message = "Book created successfully" });
        }
        
        [HttpPut]
        [Authorize]
        public IActionResult UpdateBook([FromBody] UpdateBookRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _bookRepository.UpdateBook(request);
            return Ok(new { message = "Book updated successfully" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteBook(int id)
        {
            _bookRepository.DeleteBook(id);
            return Ok(new { message = "Book deleted successfully" });
        }

    }
}
