using CSharpFunctionalExtensions;

namespace Warehouse.Domain.ValueObjects;

public class Address : ValueObject
{
    public string Value { get; private set; }
    
    public const int AddressMaxLength = 200;
    
    public Address(string value)
    {
        Value = value;
    }

    public static Result<Address> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Result.Failure<Address>("Address cannot be empty");
        
        if (value.Length > AddressMaxLength)
            return Result.Failure<Address>("Address cannot be longer than " + AddressMaxLength);
        
        return Result.Success(new Address(value.Trim()));
    }
    
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}