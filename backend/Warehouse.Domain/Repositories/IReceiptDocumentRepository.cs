using CSharpFunctionalExtensions;
using Warehouse.Domain.Aggregates;

namespace Warehouse.Domain.Repositories;

public interface IReceiptDocumentRepository : IRepository<ReceiptDocument>
{
    Task<ReceiptDocument?> GetByIdAsync(long id);
    Task<ReceiptDocument?> GetByNumberAsync(string number);
    Task AddAsync(ReceiptDocument receiptDocument);
    Task UpdateAsync(ReceiptDocument receiptDocument);
    Task RemoveAsync(long id);
    Task<List<ReceiptDocument>> GetAllAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        List<string>? numbers = null,
        List<string>? resourceNames = null,
        List<string>? unitOfMeasureNames = null);
}