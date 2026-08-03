using System.ComponentModel.DataAnnotations;

namespace RLMS.API.Models
{
    public class Member
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string MembershipNo { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? FatherName { get; set; }

        [MaxLength(20)]
        public string? Mobile { get; set; }

        [MaxLength(200)]
        public string? Email { get; set; }

        public string? Address { get; set; }

        public DateTime JoinDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}