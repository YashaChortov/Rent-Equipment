using Microsoft.EntityFrameworkCore;
using RentEquipment.Domain.Entities;

namespace RentEquipment.API.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}