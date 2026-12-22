namespace ClientManagement.API.Services;

public interface IFileStorageService
{
    Task<string> SaveAsync(IFormFile file);
    string GetPath(string fileName);
    void Delete(string fileName);
}
