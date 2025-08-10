using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.API.Models
{
    public class Book
    {
        public int Id { get; set; }
        
        public string? ISBN { get; set; }

        // Legacy fields (can be removed if not needed)
        public string? FullName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? StudentId { get; set; }

        [Required]
        public string BookId { get; set; } = default!;

        [Required]
        public string Title { get; set; } = default!;

        [Required]
        public string Subtitle { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!; // Publisher email

        [Phone]
        public string? PhoneNumber { get; set; } // Publisher phone

        [Required]
        [DataType(DataType.Date)]
        public DateTime PublicationDate { get; set; }

        public string Status { get; set; } = "Available"; // Available, Checked Out, Reserved, Maintenance, Lost

        [Required]
        public int AuthorId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation property (will be populated by service)
        public Author? Author { get; set; }

        // Computed properties for display
        public string FullTitle => $"{Title} {Subtitle}";
        
        // Computed property for age of the book
        public int Age => DateTime.Now.Year - PublicationDate.Year -
                          (DateTime.Now.DayOfYear < PublicationDate.DayOfYear ? 1 : 0);
    }
}