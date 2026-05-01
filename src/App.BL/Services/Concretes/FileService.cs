using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.Services.Abstracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;

namespace App.BL.Services.Concretes
{
    public class FileService : IFileService
    {
        //public void DeleteFile(string fileName, string folder)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<string> UploadFileAsync(IFormFile file, string folder)
        //{
        //    throw new NotImplementedException();
        //}


   
        public async Task<string> UploadFileAsync(IFormFile file, string folder)
        {
            if (file == null) return null;

            // 1. Yüklənəcək qovluğun tam yolunu tapırıq (məs: wwwroot/uploads/products)
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory() + "/wwwroot", "uploads", folder);

            // 2. Qovluq yoxdursa, yaradırıq
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            // 3. Fayl adını unikal edirik (eyni adlı şəkillər bir-birini silməsin deyə)
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            string filePath = Path.Combine(uploadFolder, fileName);

            // 4. Faylı fiziki olaraq həmin qovluğa kopyalayırıq
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 5. Bazaya yazılacaq nisbi yolu qaytarırıq
            return fileName;
        }

        public void DeleteFile(string fileName, string folder)
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory() + "/wwwroot", "uploads", folder, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

    }
}
