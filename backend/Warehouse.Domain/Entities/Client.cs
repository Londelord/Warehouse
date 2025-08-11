using CSharpFunctionalExtensions;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.ValueObjects;
using Entity = Warehouse.Domain.Common.Entity;

namespace Warehouse.Domain.Entities;

public class Client : Entity
{
    public string Name { get; private set; }
    public Address Address { get; private set; }
    public ClientStatus Status { get; private set; }

    public const int NameMaxLength = 100;

    private Client(string name, Address address, ClientStatus status)
    {
        Name = name;
        Address = address;
        Status = status;
    }

    public static Result<Client> Create(string name, Address address, ClientStatus status)
    {
        var result = ValidateName(name);

        if (result.IsFailure)
            return Result.Failure<Client>(result.Error);

        return Result.Success(new Client(name.Trim(), address, status));
    }

    public Result UpdateName(string name)
    {
        var result = ValidateName(name);
        
        if (result.IsFailure)
            return Result.Failure<Client>(result.Error);
        
        Name = name;
        return Result.Success();
    }

    private static Result ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Client>("name cannot be empty");

        if (name.Length > NameMaxLength)
            return Result.Failure<Client>($"Name must be no more than {NameMaxLength} characters.");
        return Result.Success();
    }
}