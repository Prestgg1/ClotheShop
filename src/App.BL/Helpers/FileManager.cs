using Microsoft.AspNetCore.Http;

namespace App.API.Helpers;
public static class FileManager
{
    public static async Task<string> UploadAsync(IFormFile file, string rootPath, string folder = "uploads")
    {
        if (file == null || file.Length == 0)
            throw new Exception("File boşdur");

        string path = Path.Combine(rootPath, folder);

        if (!Directory.Exists(path))
            Directory.CreateDirectory(path);

        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

        string fullPath = Path.Combine(path, fileName);

        using (FileStream stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return fileName;
    }

    public static void Delete(string rootPath, string fileName, string folder = "uploads")
    {
        string path = Path.Combine(rootPath, folder, fileName);

        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
