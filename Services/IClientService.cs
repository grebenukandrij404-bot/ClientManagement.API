using ClientManagement.API.DTOs;

namespace ClientManagement.API.Services;

public interface IClientService
{
    Task<PagedResult<ClientReadDto>> GetClientsAsync(ClientQuery query);
    Task<ClientReadDto> GetByIdAsync(int id);
    Task<ClientReadDto> CreateAsync(ClientCreateDto dto);
    Task<bool> UploadContractAsync(int id, IFormFile file);
    Task<(string Path, string OriginalName)?> GetContractAsync(int id);
    Task<bool> DeleteContractAsync(int id);
}
