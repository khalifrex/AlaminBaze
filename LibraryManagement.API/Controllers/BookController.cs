using LibraryManagement.API.Models;
using LibraryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookService;
        private readonly AuthorService _authorService;

        public BookController(BookService bookService, AuthorService authorService)
        {
            _bookService = bookService;
            _authorService = authorService;
        }

        [HttpGet]
        public IActionResult Get() => Ok(_bookService.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var book = _bookService.GetById(id);
            return book is null ? NotFound($"book not found with id {id}") : Ok(book);
        }

        [HttpGet("{authorId}")]
        public IActionResult GetByAuthor(int authorId)
        {
            var author = _authorService.GetById(authorId);
            if (author == null)
                return NotFound($"Author not found with id {authorId}");

            var books = _bookService.GetByAuthor(authorId);
            return Ok(books);
        }

        [HttpGet]
        public IActionResult Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return BadRequest("Search term cannot be empty");

            var books = _bookService.Search(searchTerm);
            return Ok(books);
        }

        [HttpPost]
        public IActionResult Post(Book model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid Book data");

            if (!_authorService.AuthorExists(model.AuthorId))
                return BadRequest($"Author with id {model.AuthorId} does not exist");

            if (_bookService.BookIdExists(model.BookId))
                return BadRequest($"Book with ID '{model.BookId}' already exists");

            if (_bookService.EmailExists(model.Email))
                return BadRequest($"Book with email '{model.Email}' already exists");

            var added = _bookService.Add(model);
            if (!added)
                return BadRequest("Failed to create book");

            return Ok("Book created successfully");
        }

        [HttpPut]
        public IActionResult Put(Book model)
        {
            if (model == null || model.Id == 0)
            {
                if (model == null)
                    return BadRequest("Model data invalid");
                else if (model.Id == 0)
                    return BadRequest($"Book Id {model.Id} is invalid");
            }

            if (!ModelState.IsValid)
                return BadRequest("Invalid book data");

            var book = _bookService.GetById(model.Id);
            if (book == null)
                return NotFound($"Book not found with id {model.Id}");

            if (!_authorService.AuthorExists(model.AuthorId))
                return BadRequest($"Author with id {model.AuthorId} does not exist");

            if (_bookService.BookIdExists(model.BookId, model.Id))
                return BadRequest($"Book with ID '{model.BookId}' already exists");

            if (_bookService.EmailExists(model.Email, model.Id))
                return BadRequest($"Book with email '{model.Email}' already exists");

            var updated = _bookService.Update(model.Id, model);
            if (!updated)
                return NotFound($"Book not found with id {model.Id}");

            return Ok("Book updated successfully");
        }

        [HttpPut("{id}/{status}")]
        public IActionResult UpdateStatus(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return BadRequest("Status cannot be empty");

            // Updated to match book-appropriate statuses
            var validStatuses = new[] { "Available", "Checked Out", "Reserved", "Maintenance", "Lost" };
            if (!validStatuses.Contains(status))
                return BadRequest($"Invalid status. Valid statuses are: {string.Join(", ", validStatuses)}");

            var book = _bookService.GetById(id);
            if (book == null)
                return NotFound($"Book not found with id {id}");

            var updated = _bookService.UpdateStatus(id, status);
            if (!updated)
                return NotFound($"Book not found with id {id}");

            return Ok("Book status updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var book = _bookService.GetById(id);
            if (book == null)
                return NotFound($"Book not found with id {id}");

            var deleted = _bookService.Delete(id);
            if (!deleted)
                return NotFound($"Book not found with id {id}");

            return Ok("Book deleted successfully");
        }
    }
}