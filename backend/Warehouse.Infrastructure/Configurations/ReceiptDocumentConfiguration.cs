using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Domain.Aggregates;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Configurations;

public class ReceiptDocumentConfiguration : IEntityTypeConfiguration<ReceiptDocumentEntity>
{
    public void Configure(EntityTypeBuilder<ReceiptDocumentEntity> builder)
    {
        builder.HasKey(rd => rd.Id);
        builder.Property(rd => rd.Number).IsRequired().HasMaxLength(ReceiptDocument.MaxNumberLength);
        builder.Property(rd => rd.Date).IsRequired();
        builder.HasIndex(rd => rd.Number).IsUnique();
    }
}