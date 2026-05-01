using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Services.Abstracts;

using App.Core.Entities;
using App.DAL.Repositories.Abstracts;
using App.DAL.Repositories.Interfaces;

namespace App.BL.Services.Concretes
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        private readonly IFileService _fileService;

        public ProductService(IProductRepository repo, IFileService fileService)
        {
            _repo = repo;
            _fileService = fileService;
        }

        public async Task<List<GetProductDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(x => new GetProductDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                Stock = x.Stock,
                About = x.About,
                CategoryName = x.Category?.Name
            }).ToList();
        }

        public async Task<GetProductDetailDto> GetByIdAsync(Guid id)
        {
            var x = await _repo.GetByIdAsync(id);

            if (x == null) throw new Exception("Product not found");

            return new GetProductDetailDto
            {
                Id = x.Id,
                Name = x.Name,
                Price = x.Price,
                Stock = x.Stock,
                About = x.About,
                CategoryId = x.CategoryId,
                CategoryName = x.Category?.Name
            };
        }

        public async Task CreateAsync(CreateProductDto dto)
        {
            string fileName = await _fileService.UploadFileAsync(dto.ImgUrl, "products");

            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                Stock = dto.Stock,
                About = dto.About,
                ImgUrl= fileName,
                CategoryId = dto.CategoryId
            };

            await _repo.CreateAsync(product);
            await _repo.SaveAsync();
        }

        public async Task UpdateAsync(Guid id, UpdateProductDto dto)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null) throw new Exception("Product not found");

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Stock = dto.Stock;
            product.About = dto.About;
            product.CategoryId = dto.CategoryId;

            await _repo.UpdateAsync(product);
            await _repo.SaveAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null) throw new Exception("Product not found");

            await _repo.DeleteAsync(product);
            await _repo.SaveAsync();
        }
    }
}
