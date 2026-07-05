using CharitySystem.Models.Entities;
using CharitySystem.Models.Entities.CharityManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CharitySystem.Models
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
           : base(options)
        {
        }

        public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();
        public DbSet<Dependent> Dependents => Set<Dependent>();
        public DbSet<Disease> Diseases => Set<Disease>();
        public DbSet<BeneficiaryDisease> BeneficiaryDiseases => Set<BeneficiaryDisease>();
        public DbSet<Charity> Charities => Set<Charity>();
        public DbSet<BeneficiaryCharity> BeneficiaryCharities => Set<BeneficiaryCharity>();
        public DbSet<AidPayment> AidPayments => Set<AidPayment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Disease>()
                .HasIndex(d => d.Name)
                .IsUnique();

            modelBuilder.Entity<Charity>()
                .HasIndex(c => c.Name)
                .IsUnique();

            modelBuilder.Entity<Beneficiary>()
                .HasIndex(b => b.NationalId)
                .IsUnique();
        }
    }
}
