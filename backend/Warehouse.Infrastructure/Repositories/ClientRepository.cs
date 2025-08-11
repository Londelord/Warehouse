using AutoMapper;
using AutoMapper.QueryableExtensions;
using CSharpFunctionalExtensions;
using Microsoft.EntityFrameworkCore;
using Warehouse.Application.DTOs;
using Warehouse.Domain.Common.Enums;
using Warehouse.Domain.Entities;
using Warehouse.Domain.Repositories;
using Warehouse.Infrastructure.DbContexts;
using Warehouse.Infrastructure.Entities;

namespace Warehouse.Infrastructure.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly WarehouseDbContext _context;
    private readonly IMapper _mapper;

    public ClientRepository(WarehouseDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task AddAsync(Client client)
    {
        var entity = _mapper.Map<ClientEntity>(client);
        await _context.Clients.AddAsync(entity);
    }

    public async Task<Client?> GetByNameAsync(string name)
    {
        var client = await _context.Clients
            .Include(c => c.Shipments)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Name == name);
        return client != null ? _mapper.Map<Client>(client) : null;
    }

    public async Task<Client?> GetByIdAsync(long id)
    {
        var  client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
        
        return client != null ? _mapper.Map<Client>(client) : null;
    }

    public async Task<List<Client>> GetAllAsync(bool archived = false)
    {
        var query = _context.Clients.AsQueryable();

        query = archived
            ? query.Where(c => c.Status == ClientStatus.Archived)
            : query.Where(c => c.Status == ClientStatus.Active);

        var clientEntities = await query.AsNoTracking().ToListAsync();
        return _mapper.Map<List<Client>>(clientEntities);
    }

    public async Task<Result<Client>> UpdateAsync(Client client)
    {
        var existing = await _context.Clients.FirstOrDefaultAsync(c => c.Id == client.Id);

        if (existing == null)
            return Result.Failure<Client>($"Client with id {client.Id} not found");

        if (existing.Name != client.Name)
        {
            var nameExists = await _context.Clients
                .AnyAsync(c => c.Name == client.Name && c.Id != client.Id);

            if (nameExists)
                return Result.Failure<Client>($"Client with name {client.Name} already exists");
        }

        existing.Name = client.Name;
        existing.Status = client.Status;
        existing.Address = client.Address.Value;

        return Result.Success(_mapper.Map<Client>(existing));
    }

    public async Task<Client> DeleteAsync(long id)
    {
        var existing = await _context.Clients
            .AsNoTracking()
            .FirstAsync(c => c.Id == id);

        _context.Clients.Remove(existing);

        return _mapper.Map<Client>(existing);
    }

    public async Task<bool> FindUsageByIdAsync(long id)
    {
        var entity = await _context.Clients
            .AsNoTracking()
            .Include(c => c.Shipments)
            .FirstAsync(c => c.Id == id);

        return entity.Shipments.Count != 0;
    }
}