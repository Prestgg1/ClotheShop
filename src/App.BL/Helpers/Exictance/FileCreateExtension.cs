using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace App.BL.Helpers.Exictance
{
    public static class FileCreateExtension
    {
        public static async Task<string> SaveFileAsync(this IFormFile file, string rootPath, string folderName)
        {
            // 1. Null check
            if (file == null)
                throw new Exception("File is null");

            // 2. Size check (max 2MB)
            if (file.Length > 2 * 1024 * 1024)
                throw new Exception("File size must be less than 2MB");

            // 3. Extension check
            var extension = Path.GetExtension(file.FileName).ToLower();

            if (extension != ".jpg" && extension != ".png" && extension != ".jpeg")
                throw new Exception("Only .jpg, .jpeg, .png allowed");

            // 4. Content type check
            if (!file.ContentType.Contains("image"))
                throw new Exception("Only image files are allowed");

            // 5. Folder path
            var folderPath = Path.Combine(rootPath, folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // 6. Unique file name
            var fileName = Guid.NewGuid().ToString() + extension;

            var fullPath = Path.Combine(folderPath, fileName);

            // 7. Save file
            using (FileStream stream = new FileStream(fullPath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 8. Return path (DB üçün)
            return "/" + folderName + "/" + fileName;
        }
        public static void DeleteFile(string rootPath, string filePath)
        {
            var fullPath = Path.Combine(rootPath, filePath.TrimStart('/'));

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
