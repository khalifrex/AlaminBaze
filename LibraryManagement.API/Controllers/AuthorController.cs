using LibraryManagement.API.Models;
using LibraryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        private readonly AuthorService _authorService;
        private readonly BookService _bookService;

        public AuthorController(AuthorService authorService, BookService bookService)
        {
            _authorService = authorService;
            _bookService = bookService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var authors = _authorService.GetAll().Select(d => new
            {
                d.Id,
                d.AuthorName,
                d.Description,
                d.CreatedAt,
                BookCount = _authorService.GetBookCount(d.Id, _bookService.GetAll())
            });
            return Ok(authors);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var author = _authorService.GetById(id);
            if (author == null)
                return NotFound($"Author not found with id {id}");

            var result = new
            {
                author.Id,
                author.AuthorName,
                author.Description,
                author.CreatedAt,
                BookCount = _authorService.GetBookCount(author.Id, _bookService.GetAll())
            };

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult GetBooks(int id)
        {
            var author = _authorService.GetById(id);
            if (author == null)
                return NotFound($"Author not found with id {id}");

            var books = _bookService.GetByAuthor(id);
            return Ok(books);
        }

        [HttpPost]
        public IActionResult Post(Author model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid author data");

            
            if (_authorService.GetByName(model.AuthorName) != null)
                return BadRequest($"Author with name '{model.AuthorName}' already exists");

            _authorService.Add(model);
            return Ok("Author created successfully");
        }

        [HttpPut]
        public IActionResult Put(Author model)
        {
            if (model == null || model.Id == 0)
            {
                if (model == null)
                    return BadRequest("Model data invalid");
                else if (model.Id == 0)
                    return BadRequest($"Author Id {model.Id} is invalid");
            }

            if (!ModelState.IsValid)
                return BadRequest("Invalid author data");

            var existingAuthor = _authorService.GetById(model.Id);
            if (existingAuthor == null)
                return NotFound($"Author not found with id {model.Id}");

            
            var authorWithSameName = _authorService.GetByName(model.AuthorName);
            if (authorWithSameName != null && authorWithSameName.Id != model.Id)
                return BadRequest($"Author with name '{model.AuthorName}' already exists");

            var updated = _authorService.Update(model.Id, model);
            if (!updated)
                return NotFound($"Author not found with id {model.Id}");

            return Ok("Author updated successfully");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var author = _authorService.GetById(id);
            if (author == null)
                return NotFound($"Author not found with id {id}");

            
            if (_bookService.HasBooksInAuthor(id))
                return BadRequest("Cannot delete author with existing books. Please reassign or delete books first.");

            var deleted = _authorService.Delete(id);
            if (!deleted)
                return NotFound($"Author not found with id {id}");

            return Ok("Author deleted successfully");
        }
    }
}