using AutoMapper;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Aggregates;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Repositories;

public class ReceiptDocumentRepository : IReceiptDocumentRepository
{
    private readonly WarehouseDbContext _context;
    private readonly IMapper _mapper;

    public ReceiptDocumentRepository(WarehouseDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ReceiptDocument?> GetByIdAsync(long id)
    {
        var entity = await _context.ReceiptDocuments
            .AsNoTracking()
            .Include(d => d.ReceiptResources)
            .ThenInclude(r => r.Resource)
            .Include(d => d.ReceiptResources)
            .ThenInclude(r => r.UnitOfMeasure)
            .FirstOrDefaultAsync(r => r.Id == id);

        return entity == null ? null : _mapper.Map<ReceiptDocument>(entity);
    }

    public async Task<ReceiptDocument?> GetByNumberAsync(string number)
    {
        var entity = await _context.ReceiptDocuments
            .AsNoTracking()
            .Include(d => d.ReceiptResources)
            .ThenInclude(r => r.Resource)
            .Include(d => d.ReceiptResources)
            .ThenInclude(r => r.UnitOfMeasure)
            .FirstOrDefaultAsync(r => r.Number == number);

        return entity == null ? null : _mapper.Map<ReceiptDocument>(entity);
    }

    public async Task AddAsync(ReceiptDocument receiptDocument)
    {
        var entity = _mapper.Map<ReceiptDocumentEntity>(receiptDocument);
        await _context.ReceiptDocuments.AddAsync(entity);
    }

    public async Task UpdateAsync(ReceiptDocument receiptDocument)
    {
        var entity = await _context.ReceiptDocuments.FirstAsync(d => d.Id == receiptDocument.Id);

        var existingResources = _context.ReceiptResources
            .Where(r => r.ReceiptDocumentId == entity.Id);

        _context.ReceiptResources.RemoveRange(existingResources);

        entity.Number = receiptDocument.Number;
        entity.Date = receiptDocument.Date;
        entity.ReceiptResources = _mapper.Map<List<ReceiptResourceEntity>>(receiptDocument.Resources);

        _context.Entry(entity).State = EntityState.Modified;
    }

    public async Task RemoveAsync(long id)
    {
        _context.ReceiptDocuments.Remove(
            await _context.ReceiptDocuments.FirstAsync(d => d.Id == id));
    }

    public async Task<List<ReceiptDocument>> GetAllAsync(
        DateTime? fromDate = null,
        DateTime? toDate = null,
        List<string>? numbers = null,
        List<string>? resourceNames = null,
        List<string>? unitOfMeasureNames = null)
    {
        var query = _context.ReceiptDocuments
            .Include(d => d.ReceiptResources)
            .ThenInclude(r => r.Resource)
            .Include(d => d.ReceiptResources)
            .ThenInclude(r => r.UnitOfMeasure)
            .AsQueryable();

        if (fromDate.HasValue)
            query = query.Where(d => d.Date >= fromDate.Value);
        if (toDate.HasValue)
            query = query.Where(d => d.Date <= toDate.Value);
        if (numbers is { Count: > 0 })
            query = query.Where(d => numbers.Contains(d.Number));
        if (resourceNames is { Count: > 0 })
            query = query.Where(d => d.ReceiptResources.Any(r => resourceNames.Contains(r.Resource.Name)));
        if (unitOfMeasureNames is { Count: > 0 })
            query = query.Where(d => d.ReceiptResources.Any(r => unitOfMeasureNames.Contains(r.UnitOfMeasure.Name)));

        var entities = await query.AsNoTracking().ToListAsync();
        return _mapper.Map<List<ReceiptDocument>>(entities);
    }
}