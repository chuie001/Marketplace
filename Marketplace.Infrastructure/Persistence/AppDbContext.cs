using Marketplace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Marketplace.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Contractor> Contractors { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<JobOffer> JobOffers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Customers (10M scale)
            modelBuilder.Entity<Customer>()
                .HasIndex(x => x.LastName);

            // Contractors (100K scale)
            modelBuilder.Entity<Contractor>()
                .HasIndex(x => x.Name);

            // Jobs
            modelBuilder.Entity<Job>()
                .HasIndex(x => x.CustomerId);

            // JobOffers
            modelBuilder.Entity<JobOffer>()
                .HasIndex(x => x.JobId);

            modelBuilder.Entity<JobOffer>()
                .HasIndex(x => x.ContractorId);

            modelBuilder.Entity<Job>()
            .HasOne(j => j.AcceptedBy) // Job has ONE Contractor (optional)
            .WithMany()   // Contractor has MANY Jobs (no reverse nav)
            .HasForeignKey(j => j.AcceptedByContractorId)  // Use THIS column as the FK
            .IsRequired(false);  // Make the FK nullable (optional relationship)

        }

    }
}