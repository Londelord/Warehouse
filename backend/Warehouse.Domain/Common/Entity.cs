using CSharpFunctionalExtensions;

namespace Warehouse.Domain.Common;

public abstract class Entity
{
    public long Id { get; private set; }
    
    public Result SetId(long id)
    {
        if (Id != 0)
            return Result.Failure("Id is already set");

        Id = id;
        return Result.Success();
    }
}