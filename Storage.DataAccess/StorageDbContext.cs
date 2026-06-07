using Microsoft.EntityFrameworkCore;
using Storage.Business.Abstractions.Equipment.Models;

namespace Storage.DataAccess
{
    public class StorageDbContext : DbContext
    {
        public StorageDbContext(DbContextOptions<StorageDbContext> options) : base(options)
        {
        }

        public DbSet<EquipmentDalModel> Equipments => Set<EquipmentDalModel>();
        public DbSet<EquipmentTypeDalModel> EquipmentTypes => Set<EquipmentTypeDalModel>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StorageDbContext).Assembly);
        }
    }
}