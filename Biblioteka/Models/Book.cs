
using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class Book
    {
        public int BookID { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;

        public string? Publisher { get; set; }

        public int? Year { get; set; }

        public bool IsAvailable { get; set; }

        public int? ReaderID { get; set; }

        public Reader? Reader { get; set; }
    }
}