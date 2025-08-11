using CSharpFunctionalExtensions;
using Entity = Warehouse.Domain.Common.Entity;

namespace Warehouse.Domain.Entities;

public class ReceiptResource : Entity
{
    public Resource Resource { get; private set; }
    public UnitOfMeasure UnitOfMeasure { get; private set; }
    public float Quantity { get; private set; }

    private ReceiptResource(Resource resource, UnitOfMeasure unitOfMeasure, float quantity)
    {
        Resource = resource;
        UnitOfMeasure = unitOfMeasure;
        Quantity = quantity;
    }

    public static Result<ReceiptResource> Create(Resource resource, UnitOfMeasure unitOfMeasure, float quantity)
    {
        if (quantity < 0)
            return Result.Failure<ReceiptResource>("Quantity cannot be negative");
        
        return Result.Success(new ReceiptResource(resource, unitOfMeasure, quantity));
    }
    
    public void UpdateQuantity(float quantity)
    {
        Quantity = quantity;
    }
}