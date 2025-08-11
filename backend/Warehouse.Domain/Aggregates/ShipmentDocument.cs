using CSharpFunctionalExtensions;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Entity = Warehouse.Domain.Common.Entity;

namespace Warehouse.Domain.Aggregates;

public class ShipmentDocument : Entity
{
    public string Number { get; private set; }
    public Client Client { get; private set; }
    public DateTime Date { get; private set; }
    public ShipmentStatus Status { get; private set; }

    private readonly List<ShipmentResource> _resources = new();
    public IReadOnlyCollection<ShipmentResource> Resources => _resources.AsReadOnly();

    public const int NumberMaxLength = 16;

    private ShipmentDocument(string number, Client client, DateTime date, ShipmentStatus status)
    {
        Number = number;
        Client = client;
        Date = date;
        Status = status;
    }

    public static Result<ShipmentDocument> Create(string number, Client client, DateTime date, ShipmentStatus status)
    {
        var result = ValidateNumber(number);
        
        if (result.IsFailure)
            return Result.Failure<ShipmentDocument>(result.Error);

        return Result.Success(new ShipmentDocument(number.Trim(), client, date, status));
    }

    public void Add(ShipmentResource resource)
    {
        _resources.Add(resource);
    }

    public void AddRange(IEnumerable<ShipmentResource> resources)
    {
        _resources.AddRange(resources);
    }

    public Result UpdateNumber(string number)
    {
        var result = ValidateNumber(number);
        
        if (result.IsFailure)
            return Result.Failure<ShipmentDocument>(result.Error);
        
        Number = number;
        return Result.Success();
    }
    
    private static Result ValidateNumber(string number)
    {
        if (string.IsNullOrEmpty(number))
            return Result.Failure<ShipmentDocument>("Shipment number cannot be empty");

        if (number.Length > NumberMaxLength)
            return Result.Failure<ShipmentDocument>($"Shipment number cannot be longer than {NumberMaxLength}");
        
        return Result.Success();
    }

    public Result Sign()
    {
        if (Status == ShipmentStatus.Signed)
            return Result.Failure("Shipment already signed");
        Status = ShipmentStatus.Signed;
        return Result.Success();
    }

    public Result Recall()
    {
        if (Status != ShipmentStatus.Signed)
            return Result.Failure("Only signed shipments can be recalled");
        Status = ShipmentStatus.Unsigned;
        return Result.Success();
    }
}