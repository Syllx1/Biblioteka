using System.ComponentModel.DataAnnotations;

namespace Biblioteka.Models
{
    public class Reader
    {
        public int ReaderID { get; set; }

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^(8|9|10|11|12)[A-ZА-Я]$")]
        public string Class { get; set; } = string.Empty;
    }
}