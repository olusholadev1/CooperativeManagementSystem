
using Microsoft.EntityFrameworkCore;
using CooperativeManagementSystem.API.Models;

namespace CooperativeManagementSystem.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Member> Members { get; set; }

        public DbSet<Loan> Loans { get; set; }

        public DbSet<LoanRepayment> LoanRepayments { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One Member can have many Loans
            modelBuilder.Entity<Loan>()
                .HasOne(l => l.Member)
                .WithMany(m => m.Loans)
                .HasForeignKey(l => l.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            // One Loan can have many LoanRepayments
            modelBuilder.Entity<LoanRepayment>()
                .HasOne(r => r.Loan)
                .WithMany(l => l.Repayments)
                .HasForeignKey(r => r.LoanId)
                .OnDelete(DeleteBehavior.Restrict);

            // Allow existing repayments to have NULL idempotency keys
            modelBuilder.Entity<LoanRepayment>()
                .Property(r => r.IdempotencyKey)
                .IsRequired(false);

            // Prevent duplicate repayment requests
            modelBuilder.Entity<LoanRepayment>()
                .HasIndex(r => r.IdempotencyKey)
                .IsUnique()
                .HasFilter("[IdempotencyKey] IS NOT NULL");

            // Configure LoanAmount precision
            modelBuilder.Entity<Loan>()
                .Property(l => l.LoanAmount)
                .HasPrecision(18, 2);

            // Configure InterestRate precision
            modelBuilder.Entity<Loan>()
                .Property(l => l.InterestRate)
                .HasPrecision(5, 2);

            // Configure AmountPaid precision
            modelBuilder.Entity<LoanRepayment>()
                .Property(r => r.AmountPaid)
                .HasPrecision(18, 2);

            // Configure User-Member relationship
            modelBuilder.Entity<User>()
                .HasOne(u => u.Member)
                .WithOne()
                .HasForeignKey<User>(u => u.MemberId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate user email addresses
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}
