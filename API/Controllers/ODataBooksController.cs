using API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [Route("odata")]
    [ApiController]
    public class ODataBooksController : ODataController
    {
        private readonly PRN221_Project_1Context _context;

        public ODataBooksController(PRN221_Project_1Context context)
        {
            _context = context;
        }

        [HttpGet("Books")]
        [EnableQuery(MaxExpansionDepth = 3, MaxAnyAllExpressionDepth = 3)]
        [Authorize]
        public IActionResult Get()
        {
            return Ok(_context.Books);
        }

        [HttpGet("Books({key})")]
        [EnableQuery]
        [Authorize]
        public IActionResult Get(int key)
        {
            var book = _context.Books.FirstOrDefault(b => b.BookId == key);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }
    }
}





