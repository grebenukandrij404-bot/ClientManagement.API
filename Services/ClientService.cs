using ClientManagement.API.Data;
using ClientManagement.API.DTOs;
using ClientManagement.API.ErrorHandling;
using ClientManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientManagement.API.Services;

public class ClientService : IClientService
{
    private readonly AppDbContext _context;
    private readonly IFileStorageService _fileStorage;

    public ClientService(AppDbContext context, IFileStorageService fileStorage)
    {
        _context = context;
        _fileStorage = fileStorage;
    }

    public async Task<PagedResult<ClientReadDto>> GetClientsAsync(ClientQuery query)
    {
        var page = query.Page;
        var pageSize = query.PageSize;

        var clients = _context.Clients.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            clients = clients.Where(c => c.FullName.Contains(search) || c.Email.Contains(search));
        }

        if (query.RegisteredFrom.HasValue)
        {
            var from = query.RegisteredFrom.Value.Date;
            clients = clients.Where(c => c.RegistrationDate >= from);
        }

        if (query.RegisteredTo.HasValue)
        {
            var to = query.RegisteredTo.Value.Date.AddDays(1);
            clients = clients.Where(c => c.RegistrationDate < to);
        }

        var descending = string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

        clients = query.SortBy?.ToLowerInvariant() switch
        {
            "fullname" => descending ? clients.OrderByDescending(c => c.FullName) : clients.OrderBy(c => c.FullName),
            "email" => descending ? clients.OrderByDescending(c => c.Email) : clients.OrderBy(c => c.Email),
            "registrationdate" => descending ? clients.OrderByDescending(c => c.RegistrationDate) : clients.OrderBy(c => c.RegistrationDate),
            _ => descending ? clients.OrderByDescending(c => c.Id) : clients.OrderBy(c => c.Id)
        };

        var totalCount = await clients.CountAsync();

        var items = await clients
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ClientReadDto
            {
                Id = c.Id,
                FullName = c.FullName,
                Email = c.Email,
                Phone = c.Phone,
                RegistrationDate = c.RegistrationDate
            })
            .ToListAsync();

        return new PagedResult<ClientReadDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ClientReadDto> GetByIdAsync(int id)
    {
        var client = await _context.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id)
            ?? throw new NotFoundException($"Клієнта з id {id} не знайдено");

        return ToReadDto(client);
    }

    public async Task<ClientReadDto> CreateAsync(ClientCreateDto dto)
    {
        var client = new Client
        {
            FullName = dto.FullName!,
            Email = dto.Email!,
            Phone = dto.Phone!,
            RegistrationDate = DateTime.UtcNow
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return ToReadDto(client);
    }

    public async Task<bool> UploadContractAsync(int id, IFormFile file)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client is null)
            return false;

        var oldFileName = client.ContractFileName;

        client.ContractFileName = await _fileStorage.SaveAsync(file);
        client.ContractOriginalName = Path.GetFileName(file.FileName);
        await _context.SaveChangesAsync();

        if (oldFileName is not null)
            _fileStorage.Delete(oldFileName);

        return true;
    }

    public async Task<(string Path, string OriginalName)?> GetContractAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client?.ContractFileName is null || client.ContractOriginalName is null)
            return null;

        var path = _fileStorage.GetPath(client.ContractFileName);

        if (!File.Exists(path))
            return null;

        return (path, client.ContractOriginalName);
    }

    public async Task<bool> DeleteContractAsync(int id)
    {
        var client = await _context.Clients.FindAsync(id);

        if (client?.ContractFileName is null)
            return false;

        var fileName = client.ContractFileName;

        client.ContractFileName = null;
        client.ContractOriginalName = null;
        await _context.SaveChangesAsync();

        _fileStorage.Delete(fileName);

        return true;
    }

    private static ClientReadDto ToReadDto(Client client)
    {
        return new ClientReadDto
        {
            Id = client.Id,
            FullName = client.FullName,
            Email = client.Email,
            Phone = client.Phone,
            RegistrationDate = client.RegistrationDate
        };
    }
}
