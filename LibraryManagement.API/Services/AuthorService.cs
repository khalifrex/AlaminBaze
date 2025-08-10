using LibraryManagement.API.Models;

namespace LibraryManagement.API.Services
{
    public class AuthorService
    {
        private readonly List<Author> _authors = new();

        public AuthorService()
        {
            
            _authors.AddRange(new[]
            {
                new Author { Id = 1, AuthorName = "Computer Science", Description = "Software development and computer systems" },
                new Author { Id = 2, AuthorName = "Business Administration", Description = "Business management and administration" },
                new Author { Id = 3, AuthorName = "Engineering", Description = "Various engineering disciplines" },
                new Author { Id = 4, AuthorName = "Arts & Literature", Description = "Creative arts and literature studies" },
                new Author { Id = 5, AuthorName = "Mathematics", Description = "Mathematical sciences and applications" }
            });
        }

        public IEnumerable<Author> GetAll() => _authors;

        public Author? GetById(int id) => _authors.FirstOrDefault(d => d.Id == id);

        public Author? GetByName(string name) => _authors.FirstOrDefault(d =>
            d.AuthorName.Equals(name, StringComparison.OrdinalIgnoreCase));

        public bool AuthorExists(int id) => _authors.Any(d => d.Id == id);

        public void Add(Author author)
        {
            author.Id = _authors.Count > 0 ? _authors.Max(d => d.Id) + 1 : 1;
            author.CreatedAt = DateTime.Now;
            _authors.Add(author);
        }

        public bool Update(int id, Author updatedAuthor)
        {
            var author = GetById(id);
            if (author == null) return false;

            author.AuthorName = updatedAuthor.AuthorName;
            author.Description = updatedAuthor.Description;

            return true;
        }

        public bool Delete(int id)
        {
            var author = GetById(id);
            if (author == null) return false;

            _authors.Remove(author);
            return true;
        }

        public int GetBookCount(int authorId, IEnumerable<Book> books)
        {
            return books.Count(s => s.AuthorId == authorId);
        }
    }
}