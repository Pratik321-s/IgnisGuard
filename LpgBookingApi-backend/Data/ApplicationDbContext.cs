using LpgBookingApi.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LpgBookingApi.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<CustomerProfile> CustomerProfiles { get; set; }
        public DbSet<Distributor> Distributors { get; set; }
        public DbSet<DeliveryAgent> DeliveryAgents { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<CustomerProfile>()
                .HasOne(c => c.User)
                .WithOne()
                .HasForeignKey<CustomerProfile>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CustomerProfile>()
                .HasIndex(c => c.ConnectionNumber)
                .IsUnique();

 
            builder.Entity<Distributor>()
                .HasOne(d => d.User)
                .WithOne()
                .HasForeignKey<Distributor>(d => d.UserId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<DeliveryAgent>()
                .HasOne(da => da.User)
                .WithOne()
                .HasForeignKey<DeliveryAgent>(da => da.UserId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Entity<DeliveryAgent>()
                .HasOne(da => da.Distributor)
                .WithMany(d => d.DeliveryAgents)
                .HasForeignKey(da => da.DistributorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .HasOne(b => b.Distributor)
                .WithMany(d => d.Bookings)
                .HasForeignKey(b => b.DistributorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .HasOne(b => b.DeliveryAgent)
                .WithMany(da => da.Bookings)
                .HasForeignKey(b => b.DeliveryAgentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .Property(b => b.TotalAmount)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Payment>()
                .HasOne(p => p.Booking)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasColumnType("decimal(18,2)");
        }
    }
}
