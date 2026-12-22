namespace ClientManagement.API.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _folder;

    public FileStorageService(IWebHostEnvironment env)
    {
        _folder = Path.Combine(env.ContentRootPath, "Uploads");
    }

    public async Task<string> SaveAsync(IFormFile file)
    {
        Directory.CreateDirectory(_folder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

        await using var stream = File.Create(GetPath(fileName));
        await file.CopyToAsync(stream);

        return fileName;
    }

    public string GetPath(string fileName)
    {
        return Path.Combine(_folder, fileName);
    }

    public void Delete(string fileName)
    {
        var path = GetPath(fileName);

        if (File.Exists(path))
            File.Delete(path);
    }
}
