using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Client.Models
{
    public class BookViewModel
    {
        public int Id { get; set; }
        public string? ISBN { get; set; }

        // Temporary old student/author fields (can be removed if not needed)
        public string? FullName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? StudentId { get; set; }

        [Required]
        [DisplayName("Book ID")]
        public string BookId { get; set; } = default!;

        [Required]
        [DisplayName("Title")]
        public string Title { get; set; } = default!;

        [Required]
        [DisplayName("Subtitle")]
        public string Subtitle { get; set; } = default!;

        [Required]
        [EmailAddress]
        [DisplayName("Publisher Email")]
        public string Email { get; set; } = default!; // ✅ renamed

        [Phone]
        [DisplayName("Publisher Phone Number")]
        public string? PhoneNumber { get; set; } // ✅ renamed

        [Required]
        [DataType(DataType.Date)]
        [DisplayName("Publication Date")]
        public DateTime PublicationDate { get; set; }

        [Required]
        public string Status { get; set; } = "Available";

        [Required]
        [DisplayName("Author")]
        public int AuthorId { get; set; }

        public DateTime CreatedAt { get; set; }

        // Navigation property for display
        public AuthorViewModel? Author { get; set; }

        // Computed property for display
        public string FullTitle => $"{Title} {Subtitle}";

        // Computed property for age of the book
        public int Age => DateTime.Now.Year - PublicationDate.Year -
                          (DateTime.Now.DayOfYear < PublicationDate.DayOfYear ? 1 : 0);
    }
}
