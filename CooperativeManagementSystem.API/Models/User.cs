
using System;

namespace CooperativeManagementSystem.API.Models
{
    public class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = "Member";

        public int? MemberId { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Member? Member { get; set; }
    }
}
