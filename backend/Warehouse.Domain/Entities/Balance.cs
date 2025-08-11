using CSharpFunctionalExtensions;
using Entity = Warehouse.Domain.Common.Entity;

namespace Warehouse.Domain.Entities;

public class Balance : Entity
{
    public Resource Resource { get; private set; }
    public UnitOfMeasure UnitOfMeasure { get; private set; }
    public float Quantity { get; private set; }

    private Balance(Resource resource, UnitOfMeasure unitOfMeasure, float quantity)
    {
        Resource = resource;
        UnitOfMeasure = unitOfMeasure;
        Quantity = quantity;
    }

    public static Result<Balance> Create(Resource resource, UnitOfMeasure unitOfMeasure, float quantity)
    {
        if (quantity < 0)
            return Result.Failure<Balance>("Quantity cannot be negative");
        
        return Result.Success(new Balance(resource, unitOfMeasure, quantity));
    }
}