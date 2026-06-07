using Storage.Business.Abstractions.Equipment.Models;
using Storage.DataAccess.Abstractions;

namespace Storage.DataAccess.Equipment
{
    public class EquipmentDao : IEquipmentDao
    {
        public Task<EquipmentDalModel> AddAsync(EquipmentDalModel model)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EquipmentDalModel>> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EquipmentTypeDalModel>> GetAllEquipmentTypesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<EquipmentDalModel> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<EquipmentTypeDalModel> GetEquipmentTypeByIdAsync(int typeId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsInventoryNumberUniqueAsync(string inventoryNumber, int? excludeId = null)
        {
            throw new NotImplementedException();
        }

        public Task<EquipmentDalModel> UpdateAsync(EquipmentDalModel model)
        {
            throw new NotImplementedException();
        }
    }
}
