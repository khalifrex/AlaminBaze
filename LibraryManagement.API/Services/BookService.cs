using LibraryManagement.API.Models;

namespace LibraryManagement.API.Services
{
    public class BookService
    {
        private readonly List<Book> _books = new();
        private readonly AuthorService _authorService;

        public BookService(AuthorService authorService)
        {
            _authorService = authorService;
            
            // Sample book data
            _books.AddRange(new[]
            {
                new Book 
                { 
                    Id = 1, 
                    BookId = "BK001", 
                    Title = "Introduction to Computer Science", 
                    Subtitle = "A Comprehensive Guide",
                    Email = "publisher1@books.com", 
                    PhoneNumber = "555-0101", 
                    PublicationDate = new DateTime(2020, 5, 15), 
                    AuthorId = 1, 
                    Status = "Available" 
                },
                new Book 
                { 
                    Id = 2, 
                    BookId = "BK002", 
                    Title = "Advanced Mathematics", 
                    Subtitle = "For Engineers",
                    Email = "publisher2@books.com", 
                    PhoneNumber = "555-0102", 
                    PublicationDate = new DateTime(2019, 8, 22), 
                    AuthorId = 2, 
                    Status = "Available" 
                },
                new Book 
                { 
                    Id = 3, 
                    BookId = "BK003", 
                    Title = "Modern Physics", 
                    Subtitle = "Concepts and Applications",
                    Email = "publisher3@books.com", 
                    PhoneNumber = "555-0103", 
                    PublicationDate = new DateTime(2021, 2, 10), 
                    AuthorId = 3, 
                    Status = "Available" 
                },
                new Book 
                { 
                    Id = 4, 
                    BookId = "BK004", 
                    Title = "Database Systems", 
                    Subtitle = "Design and Implementation",
                    Email = "publisher4@books.com", 
                    PhoneNumber = "555-0104", 
                    PublicationDate = new DateTime(2022, 11, 5), 
                    AuthorId = 4, 
                    Status = "Checked Out" 
                },
                new Book
                { 
                    Id = 5, 
                    BookId = "BK005", 
                    Title = "Software Engineering", 
                    Subtitle = "Principles and Practice",
                    Email = "publisher5@books.com", 
                    PhoneNumber = "555-0105", 
                    PublicationDate = new DateTime(2023, 7, 18), 
                    AuthorId = 5, 
                    Status = "Reserved" 
                }
            });
        }

        public IEnumerable<Book> GetAll()
        {
            return _books.Select(s => new Book
            {
                Id = s.Id,
                BookId = s.BookId,
                Title = s.Title,
                Subtitle = s.Subtitle,
                Email = s.Email,
                PhoneNumber = s.PhoneNumber,
                PublicationDate = s.PublicationDate,
                Status = s.Status,
                AuthorId = s.AuthorId,
                CreatedAt = s.CreatedAt,
                Author = _authorService.GetById(s.AuthorId)
            });
        }

        public Book? GetById(int id)
        {
            var book = _books.FirstOrDefault(s => s.Id == id);
            if (book == null) return null;

            return new Book
            {
                Id = book.Id,
                BookId = book.BookId,
                Title = book.Title,
                Subtitle = book.Subtitle,
                Email = book.Email,
                PhoneNumber = book.PhoneNumber,
                PublicationDate = book.PublicationDate,
                Status = book.Status,
                AuthorId = book.AuthorId,
                CreatedAt = book.CreatedAt,
                Author = _authorService.GetById(book.AuthorId)
            };
        }

        public IEnumerable<Book> GetByAuthor(int authorId)
        {
            return _books
                .Where(s => s.AuthorId == authorId)
                .Select(s => new Book
                {
                    Id = s.Id,
                    BookId = s.BookId,
                    Title = s.Title,
                    Subtitle = s.Subtitle,
                    Email = s.Email,
                    PhoneNumber = s.PhoneNumber,
                    PublicationDate = s.PublicationDate,
                    Status = s.Status,
                    AuthorId = s.AuthorId,
                    CreatedAt = s.CreatedAt,
                    Author = _authorService.GetById(s.AuthorId)
                });
        }

        public IEnumerable<Book> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAll();

            return _books
                .Where(s => s.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           s.Subtitle.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           s.BookId.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           s.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .Select(s => new Book
                {
                    Id = s.Id,
                    BookId = s.BookId,
                    Title = s.Title,
                    Subtitle = s.Subtitle,
                    Email = s.Email,
                    PhoneNumber = s.PhoneNumber,
                    PublicationDate = s.PublicationDate,
                    Status = s.Status,
                    AuthorId = s.AuthorId,
                    CreatedAt = s.CreatedAt,
                    Author = _authorService.GetById(s.AuthorId)
                });
        }

        public bool Add(Book book)
        {
            if (!_authorService.AuthorExists(book.AuthorId))
                return false;

            book.Id = _books.Count > 0 ? _books.Max(s => s.Id) + 1 : 1;
            book.CreatedAt = DateTime.Now;
            _books.Add(book);
            return true;
        }

        public bool Update(int id, Book updatedBook)
        {
            var book = _books.FirstOrDefault(s => s.Id == id);
            if (book == null) return false;

            if (!_authorService.AuthorExists(updatedBook.AuthorId))
                return false;

            book.BookId = updatedBook.BookId;
            book.Title = updatedBook.Title;
            book.Subtitle = updatedBook.Subtitle;
            book.Email = updatedBook.Email;
            book.PhoneNumber = updatedBook.PhoneNumber;
            book.PublicationDate = updatedBook.PublicationDate;
            book.Status = updatedBook.Status;
            book.AuthorId = updatedBook.AuthorId;

            return true;
        }

        public bool Delete(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return false;

            _books.Remove(book);
            return true;
        }

        public bool UpdateStatus(int id, string newStatus)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null) return false;

            book.Status = newStatus;
            return true;
        }

        public bool BookIdExists(string bookId, int? excludeId = null)
        {
            return _books.Any(b => b.BookId.Equals(bookId, StringComparison.OrdinalIgnoreCase) && 
                                   (excludeId == null || b.Id != excludeId));
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return _books.Any(b => b.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && 
                                   (excludeId == null || b.Id != excludeId));
        }

        public bool HasBooksInAuthor(int authorId)
        {
            return _books.Any(b => b.AuthorId == authorId);
        }
    }
}