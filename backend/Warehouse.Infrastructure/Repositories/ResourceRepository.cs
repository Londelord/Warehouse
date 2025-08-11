using AutoMapper;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Repositories;

public class ResourceRepository : IResourceRepository
{
    private readonly WarehouseDbContext _context;
    private readonly IMapper _mapper;

    public ResourceRepository(WarehouseDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    
    public async Task<Resource?> GetByNameAsync(string name)
    {
        var resource = await _context.Resources
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Name == name);
        return resource != null ? _mapper.Map<Resource>(resource) : null;
    }

    public async Task<Resource?> GetByIdAsync(long id)
    {
        var entity = await _context.Resources
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
        return entity != null ? _mapper.Map<Resource>(entity) : null;
    }

    public async Task AddAsync(Resource resource)
    {
        var entity = _mapper.Map<ResourceEntity>(resource);
        await _context.Resources.AddAsync(entity);
    }

    public async Task<List<Resource>> GetAllAsync(bool archived = false)
    {
        var query = _context.Resources.AsQueryable();

        query = archived
            ? query.Where(r => r.Status == ResourceStatus.Archived)
            : query.Where(r => r.Status == ResourceStatus.Active);

        var resourceEntities = await query.AsNoTracking().ToListAsync();
        return _mapper.Map<List<Resource>>(resourceEntities);
    }

    public async Task<Result<Resource>> UpdateAsync(Resource resource)
    {
        var existing = await _context.Resources.FirstOrDefaultAsync(c => c.Id == resource.Id);

        if (existing == null)
            return Result.Failure<Resource>($"Resource with id {resource.Id} not found");

        if (existing.Name != resource.Name)
        {
            var nameExists = await _context.Resources
                .AnyAsync(r => r.Name == resource.Name && r.Id != resource.Id);

            if (nameExists)
                return Result.Failure<Resource>($"Resource with name {resource.Name} already exists");
        }

        existing.Name = resource.Name;
        existing.Status = resource.Status;

        return Result.Success(_mapper.Map<Resource>(existing));
    }

    public async Task<Resource> DeleteAsync(long id)
    {
        var existing = await _context.Resources.FirstAsync(r => r.Id == id);
        
        _context.Resources.Remove(existing);

        return _mapper.Map<Resource>(existing);
    }

    public async Task<bool> FindUsageByIdAsync(long id)
    {
        var existing = await _context.Resources
            .AsNoTracking()
            .Include(r => r.Shipments)
            .Include(r => r.Receipts)
            .Include(r => r.Balances)
            .FirstAsync(r => r.Id == id);

        return existing.Shipments.Count != 0 || existing.Receipts.Count != 0 || existing.Balances.Count != 0;
    }
}