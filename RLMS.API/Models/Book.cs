using System.ComponentModel.DataAnnotations;

namespace RLMS.API.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string AccessionNo { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? ISBN { get; set; }

        [Required]
        [MaxLength(300)]
        public string TitleEnglish { get; set; } = string.Empty;

        [MaxLength(300)]
        public string? TitleUrdu { get; set; }

        [MaxLength(200)]
        public string? Author { get; set; }

        [MaxLength(200)]
        public string? Publisher { get; set; }

        [MaxLength(100)]
        public string? Category { get; set; }

        [MaxLength(50)]
        public string? Language { get; set; }

        public int? PublishYear { get; set; }

        [MaxLength(50)]
        public string? ShelfNo { get; set; }

        public bool IsAvailable { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}