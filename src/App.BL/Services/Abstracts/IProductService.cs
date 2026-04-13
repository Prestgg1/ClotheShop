using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.Core.Entities;

namespace App.BL.Services.Abstracts
{
    public interface IProductService
    {
        Task<List<GetProductDto>> GetAllAsync();
        Task<GetProductDetailDto> GetByIdAsync(Guid id);
        Task CreateAsync(CreateProductDto dto);
        Task UpdateAsync(Guid id, UpdateProductDto dto);
        Task DeleteAsync(Guid id);
    }
}
