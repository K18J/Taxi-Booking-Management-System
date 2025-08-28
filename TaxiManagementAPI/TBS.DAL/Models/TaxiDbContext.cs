using Microsoft.EntityFrameworkCore;

namespace TBS.DAL;

public partial class TaxiDbContext : DbContext
{
    public TaxiDbContext()
    {
    }

    public TaxiDbContext(DbContextOptions<TaxiDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Area> Areas { get; set; }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Decline> Declines { get; set; }

    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<Location> Locations { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<PaymentMode> PaymentModes { get; set; }

    public virtual DbSet<Rating> Ratings { get; set; }

    public virtual DbSet<Ride> Rides { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<SettingType> SettingTypes { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<Status> Statuses { get; set; }

    public virtual DbSet<StatusType> StatusTypes { get; set; }

    public virtual DbSet<UserDetail> UserDetails { get; set; }

    public virtual DbSet<Vehicle> Vehicles { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Initial Catalog=TaxiManagementSystem;user id=sa;password=ITT@123456;TrustServerCertificate=True;MultipleActiveResultSets=true;");
        }
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasOne(d => d.City).WithMany(p => p.Areas).HasConstraintName("FK_Area_City");
        });

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasOne(d => d.State).WithMany(p => p.Cities).HasConstraintName("FK_City_State");
        });

        modelBuilder.Entity<Decline>(entity =>
        {
            entity.HasOne(d => d.Ride).WithMany(p => p.Declines)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Decline_Ride");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasOne(d => d.CurrentLocation).WithMany(p => p.Drivers).HasConstraintName("FK_Driver_Location");

            entity.HasOne(d => d.DriverNavigation).WithMany(p => p.Drivers).HasConstraintName("FK_Driver_UserDetail");

            entity.HasOne(d => d.Vehicle).WithMany(p => p.Drivers).HasConstraintName("FK_Driver_Vehicle");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasOne(d => d.Area).WithMany(p => p.Locations).HasConstraintName("FK_Location_Area");
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasOne(d => d.PayMode).WithMany(p => p.Payments).HasConstraintName("FK_Payment_PaymentMode");

            entity.HasOne(d => d.Status).WithMany(p => p.Payments).HasConstraintName("FK_Payment_Status");
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.HasOne(d => d.Ride).WithMany(p => p.Ratings).HasConstraintName("FK_Rating_Ride");
        });

        modelBuilder.Entity<Ride>(entity =>
        {
            entity.HasOne(d => d.Destination).WithMany(p => p.RideDestinations).HasConstraintName("FK_Ride_Location1");

            entity.HasOne(d => d.Driver).WithMany(p => p.RideDrivers).HasConstraintName("FK_Ride_UserDetail1");

            entity.HasOne(d => d.Payment).WithMany(p => p.Rides).HasConstraintName("FK_Ride_Payment");

            entity.HasOne(d => d.PickUp).WithMany(p => p.RidePickUps).HasConstraintName("FK_Ride_Location");

            entity.HasOne(d => d.Status).WithMany(p => p.Rides).HasConstraintName("FK_Ride_Status");

            entity.HasOne(d => d.User).WithMany(p => p.RideUsers).HasConstraintName("FK_Ride_UserDetail");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasOne(d => d.SettingType).WithMany(p => p.Settings).HasConstraintName("FK_Setting_SettingType");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.HasOne(d => d.StatusType).WithMany(p => p.Statuses).HasConstraintName("FK_Status_StatusType");
        });

        modelBuilder.Entity<UserDetail>(entity =>
        {
            entity.HasOne(d => d.Role).WithMany(p => p.UserDetails).HasConstraintName("FK_UserDetail_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
