using CSharpFunctionalExtensions;
using Warehouse.Domain.Common.Enums;
using Entity = Warehouse.Domain.Common.Entity;

namespace Warehouse.Domain.Entities;

public class Resource : Entity
{
    public string Name { get; private set; }
    public ResourceStatus Status { get; private set; }
    
    public const int NameMaxLength = 200;

    public Resource(string name, ResourceStatus status)
    {
        Name = name;
        Status = status;
    }

    public static Result<Resource> Create(string name, ResourceStatus status)
    {
        if (string.IsNullOrEmpty(name))
            return Result.Failure<Resource>("Name cannot be empty");
        
        if (name.Length > NameMaxLength)
            return Result.Failure<Resource>($"The resource name must be no more than {NameMaxLength} characters.");
        
        return Result.Success(new Resource(name.Trim(), status));
    }
}