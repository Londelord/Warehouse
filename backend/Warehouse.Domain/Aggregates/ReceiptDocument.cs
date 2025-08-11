using CSharpFunctionalExtensions;
using Warehouse.Domain.Entities;
using Entity = Warehouse.Domain.Common.Entity;

namespace Warehouse.Domain.Aggregates;

public class ReceiptDocument : Entity
{
    public string Number { get; private set; }
    public DateTime Date { get; private set; }

    private readonly List<ReceiptResource> _resources = new();
    public IReadOnlyCollection<ReceiptResource> Resources => _resources.AsReadOnly();

    public const int MaxNumberLength = 16;

    private ReceiptDocument(string number, DateTime date)
    {
        Number = number;
        Date = date;
    }

    public static Result<ReceiptDocument> Create(string number, DateTime date, IEnumerable<ReceiptResource> resources)
    {
        var result = ValidateNumber(number);
        
        if (result.IsFailure)
            return Result.Failure<ReceiptDocument>(result.Error);

        var document = new ReceiptDocument(number.Trim(), date);

        document.AddRange(resources);

        return Result.Success(document);
    }

    public void Add(ReceiptResource resource)
    {
        _resources.Add(resource);
    }

    public void AddRange(IEnumerable<ReceiptResource> resources)
    {
        _resources.AddRange(resources);
    }

    public Result UpdateNumber(string number)
    {
        var result = ValidateNumber(number);
        if (result.IsFailure)
            return Result.Failure(result.Error);
        Number = number.Trim();
        return Result.Success();
    }
    
    public Result UpdateResource(ReceiptResource resource)
    {
        var existing = _resources.FirstOrDefault(rr =>
            rr.Resource.Name == resource.Resource.Name &&
            rr.UnitOfMeasure.Name == resource.UnitOfMeasure.Name);

        if (existing == null)
            return Result.Failure($"Resource '{resource.Resource.Name}' not found");

        existing.UpdateQuantity(resource.Quantity); 

        return Result.Success();
    }
    
    public void Remove(ReceiptResource resource)
    {
        _resources.Remove(resource);
    }

    private static Result ValidateNumber(string number)
    {
        if (string.IsNullOrEmpty(number))
            return Result.Failure<ReceiptDocument>("Document number cannot be empty");

        if (number.Length > MaxNumberLength)
            return Result.Failure<ReceiptDocument>("Document number cannot be longer than " + MaxNumberLength);
        
        return Result.Success();
    }
}