
using Microsoft.EntityFrameworkCore;

namespace MousqeNeed.Models
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        public DbSet<User> TBUsers { get; set; }
        public DbSet<Role> TBRoles { get; set; }
        public DbSet<Employee> TBEmployees { get; set; }
        public DbSet<MosqueRepresentative> TBMosqueRepresentatives { get; set; }
        public DbSet<Donor> TBDonors { get; set; }
        public DbSet<Mosque> TBMosques { get; set; }
        public DbSet<Request> TBRequests { get; set; }
        public DbSet<Need> TBNeeds { get; set; }
        public DbSet<Contribution> TBContributions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Donor>()
                .HasOne(d => d.User)
                .WithOne()
                .HasForeignKey<Donor>(d => d.UserID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Contribution>()
                .HasOne(c => c.N_ID)
                .WithMany()
                .HasForeignKey(c => c.NeedID)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Contribution>()
                .HasOne(c => c.D_ID)
                .WithMany()
                .HasForeignKey(c => c.DonorID)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
