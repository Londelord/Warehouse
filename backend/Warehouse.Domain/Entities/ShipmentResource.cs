using CSharpFunctionalExtensions;

namespace Warehouse.Domain.Entities;

public class ShipmentResource : Entity
{
    public Resource Resource { get; private set; }
    public UnitOfMeasure UnitOfMeasure { get; private set; }
    public float Quantity { get; private set; }

    private ShipmentResource(Resource resource, UnitOfMeasure unitOfMeasure, float quantity)
    {
        Resource = resource;
        UnitOfMeasure = unitOfMeasure;
        Quantity = quantity;
    }

    public static Result<ShipmentResource> Create(Resource resource, UnitOfMeasure unitOfMeasure, float quantity)
    {
        if (quantity < 0)
            return Result.Failure<ShipmentResource>("Quantity cannot be negative");

        return Result.Success(new ShipmentResource(resource, unitOfMeasure, quantity));
    }
    
    public void UpdateQuantity(float quantity)
    {
        Quantity = quantity;
    }
}