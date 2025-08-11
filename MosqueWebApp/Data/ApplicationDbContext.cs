using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MosqueWebApp.Models;


namespace MosqueWebApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets pour les modèles de votre camarade
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<DonationCategory> Categories { get; set; }
        public DbSet<ContentComment> ContentInteractions { get; set; }
        public DbSet<EventRegistration> EventRegistrations { get; set; }
        public DbSet<Mosque> Mosques { get; set; }
        public DbSet<MosqueAdmin> MosqueAdmins { get; set; }
        public DbSet<PrayerTime> PrayerTimes { get; set; }
        public DbSet<SpiritualContent> SpiritualContents { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configuration des relations
            builder.Entity<UserProfile>()
                .HasOne(p => p.User)
                .WithOne(u => u.Profile)
                .HasForeignKey<UserProfile>(p => p.UserId);

            // Désactiver la suppression en cascade pour toutes les relations
            foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            // Autres configurations si nécessaire
        }

    }
}
