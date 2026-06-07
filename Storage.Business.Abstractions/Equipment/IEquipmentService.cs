using Storage.Business.Abstractions.Equipment.Models;

namespace Storage.Business.Abstractions.Equipment
{
    public interface IEquipmentService
    {
        Task<EquipmentModel> GetByIdAsync(int id);
        Task<IEnumerable<EquipmentModel>> GetAllAsync();
        Task<EquipmentModel> CreateAsync(EquipmentModel model);
        Task<EquipmentModel> UpdateAsync(EquipmentModel model);
        Task<bool> DeleteAsync(int id);
    }
}
