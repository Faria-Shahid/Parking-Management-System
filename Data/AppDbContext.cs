using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
    public DbSet<ParkingLot> ParkingLots { get; set; }
    public DbSet<Floor> Floors { get; set; }
    public DbSet<ParkingSpot> ParkingSpots { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<ParkingTicket> ParkingTickets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Car>();
        modelBuilder.Entity<Motorcycle>();
        modelBuilder.Entity<Truck>();

        modelBuilder.Entity<CompactParkingSpot>();
        modelBuilder.Entity<LargeParkingSpot>();
        modelBuilder.Entity<HandicappedParkingSpot>();

        modelBuilder.Entity<Vehicle>()
            .HasIndex(v => v.PlateNumber)
            .IsUnique();
    }

    public async Task SeedAsync()
    {
        if (ParkingLots.Any()) return;

        var lot = new ParkingLot { Name = "Main Parking Lot" };
        ParkingLots.Add(lot);
        await SaveChangesAsync();

        var floor1 = new Floor { ParkingLotId = lot.Id };
        var floor2 = new Floor { ParkingLotId = lot.Id };
        Floors.AddRange(floor1, floor2);
        await SaveChangesAsync();

        var spots = new List<ParkingSpot>
        {
            new CompactParkingSpot { FloorId = floor1.Id },
            new CompactParkingSpot { FloorId = floor1.Id },
            new CompactParkingSpot { FloorId = floor1.Id },
            new LargeParkingSpot { FloorId = floor1.Id },
            new LargeParkingSpot { FloorId = floor1.Id },
            new HandicappedParkingSpot { FloorId = floor1.Id },
            new CompactParkingSpot { FloorId = floor2.Id },
            new CompactParkingSpot { FloorId = floor2.Id },
            new LargeParkingSpot { FloorId = floor2.Id },
            new LargeParkingSpot { FloorId = floor2.Id },
            new HandicappedParkingSpot { FloorId = floor2.Id },
        };
        ParkingSpots.AddRange(spots);
        await SaveChangesAsync();
    }
}