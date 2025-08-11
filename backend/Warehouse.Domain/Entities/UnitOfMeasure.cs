using CSharpFunctionalExtensions;
using Warehouse.Domain.Common.Enums;
using Entity = Warehouse.Domain.Common.Entity;

namespace Warehouse.Domain.Entities;

public class UnitOfMeasure : Entity
{
    public string Name { get; private set; }
    public UnitOfMeasureStatus Status { get; private set; }

    public const int NameMaxLength = 20;

    private UnitOfMeasure(string name, UnitOfMeasureStatus status)
    {
        Name = name;
        Status = status;
    }

    public static Result<UnitOfMeasure> Create(string name, UnitOfMeasureStatus status)
    {
        if (string.IsNullOrEmpty(name))
            return Result.Failure<UnitOfMeasure>("Name cannot be empty");

        if (name.Length > NameMaxLength)
            return Result.Failure<UnitOfMeasure>(
                $"The unit of measure name must be no more than {NameMaxLength} characters.");
        
        return Result.Success(new UnitOfMeasure(name.Trim(), status));
    }
}