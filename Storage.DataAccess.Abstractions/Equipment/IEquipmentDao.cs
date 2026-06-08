using Storage.Business.Abstractions.Equipment.Models;

namespace Storage.DataAccess.Abstractions
{
    public interface IEquipmentDao
    {
        Task<EquipmentDalModel?> GetByIdAsync(int id);
        Task<IEnumerable<EquipmentDalModel>> GetAllAsync();
        Task<EquipmentDalModel> AddAsync(EquipmentDalModel model);
        Task<EquipmentDalModel> UpdateAsync(EquipmentDalModel model);
        Task<bool> DeleteAsync(int id);
        Task<bool> IsInventoryNumberUniqueAsync(string inventoryNumber, int? excludeId = null);
        Task<EquipmentTypeDalModel?> GetEquipmentTypeByIdAsync(int typeId);
        Task<IEnumerable<EquipmentTypeDalModel>> GetAllEquipmentTypesAsync();
    }
}
