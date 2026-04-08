using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace App.BL.Services.Abstracts
{
    public  interface IFileService
    {
        Task<string> UploadAsync(IFormFile file);
    }
}

