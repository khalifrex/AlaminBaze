using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Client.Models
{
    public class AuthorViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [DisplayName("Author Name")]
        public string AuthorName { get; set; } = default!;
        
        [DisplayName("Description")]
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public int BookCount { get; set; }
    }
}
