using System.ComponentModel.DataAnnotations;

namespace Shared.Models
{
    public class Word
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string English { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Chinese { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Example { get; set; } = string.Empty;

        public int Difficulty { get; set; } = 1;

        public int CategoryId { get; set; } = 1;
    }
}