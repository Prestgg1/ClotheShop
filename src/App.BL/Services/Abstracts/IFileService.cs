using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace App.BL.Services.Abstracts
{
    public interface IFileService
    {
        // Faylı yükləyir və bazaya yazılacaq string yolu qaytarır
        Task<string> UploadFileAsync(IFormFile file, string folder);

        // Köhnə şəkli silmək üçün (Update və ya Delete zamanı lazım olacaq)
        void DeleteFile(string fileName, string folder);
    }
}
