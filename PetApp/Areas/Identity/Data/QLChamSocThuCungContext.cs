using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QLChamSocThuCung.Models;

namespace QLChamSocThuCung.Data;

public class QLChamSocThuCungContext : IdentityDbContext<IdentityUser>
{
    public QLChamSocThuCungContext(DbContextOptions<QLChamSocThuCungContext> options)
        : base(options)
    {
    }
    public DbSet<VaccineSchedule> VaccineSchedules { get; set; }
    public DbSet<Product> Products { get; set; }

    public DbSet<Order> Orders { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
   
    }
}
