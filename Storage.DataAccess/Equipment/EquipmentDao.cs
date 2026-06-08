using Microsoft.EntityFrameworkCore;
using Storage.Business.Abstractions.Equipment.Models;
using Storage.DataAccess.Abstractions;

namespace Storage.DataAccess.Equipment
{
    public class EquipmentDao(StorageDbContext context) : IEquipmentDao
    {

        public async Task<EquipmentDalModel?> GetByIdAsync(int id)
        {
            return await context.Equipments
                .AsNoTracking()
                .Include(e => e.EquipmentType)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<IEnumerable<EquipmentDalModel>> GetAllAsync()
        {
            return await context.Equipments
                .AsNoTracking()
                .Include(e => e.EquipmentType)
                .OrderBy(e => e.InventoryNumber)
                .ToListAsync();
        }

        public async Task<EquipmentDalModel> AddAsync(EquipmentDalModel model)
        {
            await context.Equipments.AddAsync(model);
            await context.SaveChangesAsync();
            return await GetByIdAsync(model.Id) ?? model;
        }

        public async Task<EquipmentDalModel> UpdateAsync(EquipmentDalModel model)
        {
            context.Equipments.Update(model);
            await context.SaveChangesAsync();
            return await GetByIdAsync(model.Id) ?? model;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await context.Equipments.FindAsync(id);
            if (entity == null)
                return false;

            context.Equipments.Remove(entity);
            await context.SaveChangesAsync();

            return true;
        }

        public async Task<EquipmentTypeDalModel?> GetEquipmentTypeByIdAsync(int typeId)
        {
            return await context.EquipmentTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == typeId);
        }

        public async Task<IEnumerable<EquipmentTypeDalModel>> GetAllEquipmentTypesAsync()
        {
            return await context.EquipmentTypes
                .AsNoTracking()
                .OrderBy(t => t.Name)
                .ToListAsync();
        }

        public async Task<bool> IsInventoryNumberUniqueAsync(string inventoryNumber, int? excludeId = null)
        {
            var query = context.Equipments
                .AsNoTracking()
                .Where(e => e.InventoryNumber == inventoryNumber);

            if (excludeId.HasValue)
                query = query.Where(e => e.Id != excludeId.Value);

            return !await query.AnyAsync();
        }
    }
}
