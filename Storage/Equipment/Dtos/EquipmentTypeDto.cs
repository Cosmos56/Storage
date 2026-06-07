namespace Storage.Equipment.Dtos
{
    public class EquipmentTypeDto
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; }
        public string Name { get; set; }
        public EquipmentTypeDto EquipmentType { get; set; }
        public int RoomNumber { get; set; }
    }
}
