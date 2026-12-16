
using System;
using System.Collections.Generic;

namespace CooperativeManagementSystem.API.Models
{
    public class Member
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime DateJoined { get; set; } = DateTime.UtcNow;

        // Navigation properties

        public ICollection<Loan> Loans { get; set; }
            = new List<Loan>();
    }
}
