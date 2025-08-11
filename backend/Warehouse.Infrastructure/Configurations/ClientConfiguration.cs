using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Warehouse.Domain.Entities;
using Warehouse.Domain.ValueObjects;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<ClientEntity>
{
    public void Configure(EntityTypeBuilder<ClientEntity> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(Client.NameMaxLength);
        builder.Property(c => c.Status).IsRequired();
        builder.Property(c => c.Address).IsRequired().HasMaxLength(Address.AddressMaxLength);
        builder.HasIndex(c => c.Name).IsUnique();
    }
}