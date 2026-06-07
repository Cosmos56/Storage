using Storage.Business.Abstractions.Equipment.Models;
using Storage.Equipment.Dtos;

namespace Storage.Equipment
{
    public static class EquipmentMapper
    {
        public static EquipmentModel ToModel(this EquipmentDto dto)
        {
            if (dto == null) return null;

            return new EquipmentModel
            {
                Id = dto.Id,
                InventoryNumber = dto.InventoryNumber,
                Name = dto.Name,
                EquipmentType = new EquipmentTypeModel
                {
                    Id = dto.EquipmentType.Id,
                    Name = dto.EquipmentType.Name
                },
                RoomNumber = dto.RoomNumber
            };
        }

        public static EquipmentDto ToDto(this EquipmentModel model)
        {
            if (model == null) return null;

            return new EquipmentDto
            {
                Id = model.Id,
                InventoryNumber = model.InventoryNumber,
                Name = model.Name,
                EquipmentType = new EquipmentTypeDto
                {
                    Id = model.EquipmentType.Id,
                    Name = model.EquipmentType.Name
                },
                RoomNumber = model.RoomNumber
            };
        }

        public static List<EquipmentDto> ToDtoList(this IEnumerable<EquipmentModel> models)
        {
            return models?.Select(ToDto).ToList() ?? new List<EquipmentDto>();
        }

        public static List<EquipmentModel> ToModelList(this IEnumerable<EquipmentDto> dtos)
        {
            return dtos?.Select(ToModel).ToList() ?? new List<EquipmentModel>();
        }
    }
}