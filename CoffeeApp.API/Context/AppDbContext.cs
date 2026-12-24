using CoffeeApp.API.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoffeeApp.API.Context
{
    public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser, AppRole, int>(options)
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<Subscriber> Subscribers { get; set; }
        public DbSet<Offer> Offers { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }
        public DbSet<WorkingHour> WorkingHours { get; set; }
        public DbSet<SocialMedia> SocialMedias { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Product>().Property(x => x.Price).HasPrecision(18, 2);
            builder.Entity<Product>().HasOne(x => x.Category)
                                     .WithMany(x => x.Products)
                                     .HasForeignKey(x => x.CategoryId)
                                     .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Subscriber>().HasIndex(x => x.Email).IsUnique();
        }
    }
}
