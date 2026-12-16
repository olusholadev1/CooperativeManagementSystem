
using System.ComponentModel.DataAnnotations;

namespace CooperativeManagementSystem.API.DTOs
{
    public class RegisterUserDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        public int? MemberId { get; set; }
    }
}
