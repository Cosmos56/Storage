using Storage.Business.Abstractions.Equipment.Models;

namespace Storage.Business.Equipment
{
    public static class EquipmentMapper
    {
        public static EquipmentDalModel ToDalModel(this EquipmentModel model)
        {
            if (model == null) 
                return null;

            return new EquipmentDalModel
            {
                Id = model.Id,
                InventoryNumber = model.InventoryNumber,
                Name = model.Name,
                EquipmentType = model.EquipmentType.ToDalModel(),
                RoomNumber = model.RoomNumber
            };
        }

        public static EquipmentModel ToModel(this EquipmentDalModel dalModel)
        {
            if (dalModel == null) 
                return null;

            return new EquipmentModel
            {
                Id = dalModel.Id,
                InventoryNumber = dalModel.InventoryNumber,
                Name = dalModel.Name,
                EquipmentType = dalModel.EquipmentType.ToModel(),
                RoomNumber = dalModel.RoomNumber
            };
        }

        public static EquipmentTypeModel ToModel(this EquipmentTypeDalModel dalModel)
        {
            if (dalModel == null)
                return null;

            return new EquipmentTypeModel
                {
                    Id = dalModel.Id,
                    Name = dalModel.Name
                };
        }

        public static EquipmentTypeDalModel ToDalModel(this EquipmentTypeModel model)
        {
            if (model == null)
                return null;

            return new EquipmentTypeDalModel
            {
                Id = model.Id,
                Name = model.Name
            };
        }

        public static IEnumerable<EquipmentModel> ToModelList(this IEnumerable<EquipmentDalModel> dalModels)
        {
            return dalModels?.Select(ToModel).ToList() ?? new List<EquipmentModel>();
        }
    }
}