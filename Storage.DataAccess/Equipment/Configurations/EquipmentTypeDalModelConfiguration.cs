using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Storage.Business.Abstractions.Equipment.Models;

public class EquipmentTypeDalModelConfiguration : IEntityTypeConfiguration<EquipmentTypeDalModel>
{
    public void Configure(EntityTypeBuilder<EquipmentTypeDalModel> builder)
    {
        builder.ToTable("EquipmentTypes");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(128);

        builder.HasIndex(e => e.Name)
            .IsUnique()
            .HasDatabaseName("UX_EquipmentTypes_Name");
    }
}