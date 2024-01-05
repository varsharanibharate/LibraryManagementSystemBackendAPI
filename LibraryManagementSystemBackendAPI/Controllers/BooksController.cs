using LibraryManagementSystemBackendAPI.Models;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystemBackendAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[EnableCors("AllowOrigin")]
    public class BooksController : ControllerBase
    {
        private readonly DataContext _dataContext;
        public BooksController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        // Get Method
        [HttpGet]
        public async Task<ActionResult<Book>> GetBooks()
        {
            if (_dataContext == null)
                return NotFound();
            return Ok(await _dataContext.Books.ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Book>> GetBook(int id)
        {
            var dbBook = await _dataContext.Books.FindAsync(id);
            if (dbBook == null)
                return NotFound();
            return dbBook;
        }

        //Post Method
        [HttpPost]

        public async Task<ActionResult<Book>> PostBook(Book book)
        {
            _dataContext.Books.Add(book);
            await _dataContext.SaveChangesAsync();
            return Ok(await _dataContext.Books.ToListAsync());
        }


        //Put Method
        [HttpPut]
        public async Task<ActionResult<Book>> UpdateBook(Book book)
        {
            var dbBook = await _dataContext.Books.FindAsync(book.Id);
            if (dbBook == null)
                return NotFound();
            dbBook.Title = book.Title;
            dbBook.Author = book.Author;
            dbBook.Category = book.Category;
            dbBook.Quantity = book.Quantity;
            dbBook.PublishedYear = book.PublishedYear;
            dbBook.ShelfLocation = book.ShelfLocation;
            dbBook.CoverImageURL = book.CoverImageURL;
            await _dataContext.SaveChangesAsync();
            return Ok(await _dataContext.Books.ToListAsync());
        }

        //Delete Method
        [HttpDelete]

        public async Task<ActionResult<Book>> DeleteBook(int id)
        {
            var dbBook = await _dataContext.Books.FindAsync(id);
            if (dbBook == null)
                return NotFound();
            _dataContext.Books.Remove(dbBook);
            await _dataContext.SaveChangesAsync();

            return Ok(await _dataContext.Books.ToListAsync());
        }
    }
}
