using Storage.Business.Abstractions.Equipment;
using Storage.Business.Abstractions.Equipment.Models;
using Storage.DataAccess.Abstractions;

namespace Storage.Business.Equipment
{
    public class EquipmentService : IEquipmentService
    {
        private readonly IEquipmentDao _equipmentDao;

        public EquipmentService(IEquipmentDao equipmentDao)
        {
            _equipmentDao = equipmentDao;
        }

        public async Task<EquipmentModel> GetByIdAsync(int id)
        {
            var result = await _equipmentDao.GetByIdAsync(id);
            return result.ToModel();
        }

        public async Task<IEnumerable<EquipmentModel>> GetAllAsync()
        {
            var result = await _equipmentDao.GetAllAsync();
            return result.ToModelList();
        }

        public async Task<EquipmentModel> CreateAsync(EquipmentModel model)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(model.InventoryNumber))
                throw new ArgumentException("Inventory number is required");

            if (string.IsNullOrWhiteSpace(model.Name))
                throw new ArgumentException("Name is required");

            if (model.RoomNumber < 1 || model.RoomNumber > 1000)
                throw new ArgumentException("Room number must be between 1 and 1000");

            if (model.EquipmentType == null || model.EquipmentType.Id <= 0)
                throw new ArgumentException("Equipment type is required");

            // Check uniqueness of inventory number
            var isUnique = await _equipmentDao.IsInventoryNumberUniqueAsync(model.InventoryNumber);
            if (!isUnique)
                throw new InvalidOperationException($"Inventory number '{model.InventoryNumber}' already exists");

            // Check equipment type exists
            var existingType = await _equipmentDao.GetEquipmentTypeByIdAsync(model.EquipmentType.Id);
            if (existingType == null)
                throw new ArgumentException($"Equipment type with Id {model.EquipmentType.Id} does not exist");

            //// Set full type info
            //model.EquipmentType = existingType.ToModel();

            var result = await _equipmentDao.AddAsync(model.ToDalModel());
            return result.ToModel();
        }

        public async Task<EquipmentModel> UpdateAsync(EquipmentModel model)
        {
            if (model.Id <= 0)
                throw new ArgumentException("Invalid Id");

            if (string.IsNullOrWhiteSpace(model.InventoryNumber))
                throw new ArgumentException("Inventory number is required");

            if (string.IsNullOrWhiteSpace(model.Name))
                throw new ArgumentException("Name is required");

            if (model.RoomNumber < 1 || model.RoomNumber > 1000)
                throw new ArgumentException("Room number must be between 1 and 1000");

            if (model.EquipmentType == null || model.EquipmentType.Id <= 0)
                throw new ArgumentException("Equipment type is required");

            // Check uniqueness excluding current record
            var isUnique = await _equipmentDao.IsInventoryNumberUniqueAsync(model.InventoryNumber, model.Id);
            if (!isUnique)
                throw new InvalidOperationException($"Inventory number '{model.InventoryNumber}' already exists");

            // Check equipment type exists
            var existingType = await _equipmentDao.GetEquipmentTypeByIdAsync(model.EquipmentType.Id);
            if (existingType == null)
                throw new ArgumentException($"Equipment type with Id {model.EquipmentType.Id} does not exist");

            //// Set full type info
            //model.EquipmentType = existingType;

            var result = await _equipmentDao.UpdateAsync(model.ToDalModel());
            return result.ToModel();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _equipmentDao.DeleteAsync(id);
        }
    }
}
