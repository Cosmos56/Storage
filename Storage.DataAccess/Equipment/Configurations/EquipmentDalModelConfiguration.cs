using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Storage.Business.Abstractions.Equipment.Models;

namespace Storage.DataAccess.Equipment.Configurations;

public class EquipmentDalModelConfiguration : IEntityTypeConfiguration<EquipmentDalModel>
{
    public void Configure(EntityTypeBuilder<EquipmentDalModel> builder)
    {
        builder.ToTable("Equipments");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.InventoryNumber)
            .IsRequired()
            .HasMaxLength(32);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(e => e.RoomNumber)
            .IsRequired();

        builder.HasIndex(e => e.EquipmentTypeId)
            .HasDatabaseName("IX_Equipments_EquipmentTypeId");

        builder.HasIndex(e => e.InventoryNumber)
            .IsUnique()
            .HasDatabaseName("UX_Equipments_InventoryNumber");

        builder.HasOne(e => e.EquipmentType)         // Поле навигации на главную сущность
            .WithMany()                              // Нет поля для обратной навигации
            .HasPrincipalKey(t => t.Id)              // PK в главной сущности (EquipmentType)
            .HasForeignKey(e => e.EquipmentTypeId)   // FK в зависимой сущности (Equipment)
            .OnDelete(DeleteBehavior.Restrict);      // Запрет удаления типа, если есть оборудование
    }
}