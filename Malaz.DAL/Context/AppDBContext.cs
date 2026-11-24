using Malaz.DAL.Entities;
namespace Malaz.DAL.Context;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{

    
    public DbSet<Hospital> Hospitals { get; set; }

    public DbSet<Department> Departments { get; set; }
    public DbSet<Bed> Beds { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<SosRequest> SosRequests { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
    public DbSet<Notification> Notifications { get; set; }


    public AppDbContext(DbContextOptions options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
    
}
