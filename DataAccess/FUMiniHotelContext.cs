using BusinessObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace DataAccess
{
    public class FUMiniHotelContext : DbContext
    {
        public FUMiniHotelContext() { }
        public FUMiniHotelContext(DbContextOptions<FUMiniHotelContext> options) : base(options) { }

        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<RoomType> RoomTypes { get; set; }
        public virtual DbSet<RoomInformation> RoomInformations { get; set; }
        public virtual DbSet<BookingReservation> BookingReservations { get; set; }
        public virtual DbSet<BookingDetail> BookingDetails { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfiguration config = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", true, true)
                    .Build();
                string connectionString = config.GetConnectionString("FUMiniHotelManagementDB");
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>().ToTable("Customer");
            modelBuilder.Entity<RoomType>().ToTable("RoomType");
            modelBuilder.Entity<RoomInformation>().ToTable("RoomInformation");
            modelBuilder.Entity<BookingReservation>().ToTable("BookingReservation");
            modelBuilder.Entity<BookingDetail>().ToTable("BookingDetail");

            modelBuilder.Entity<BookingDetail>()
                .HasKey(bd => new { bd.BookingReservationID, bd.RoomID });
        }
    }
}
