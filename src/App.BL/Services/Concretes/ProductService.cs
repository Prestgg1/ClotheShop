using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Services.Abstracts;

using App.Core.Entities;
using App.DAL.Repositories.Abstracts;
using App.API.Helpers;


namespace App.BL.Services.Concretes
{
    public class ProductService : IProductService 
    {
        private readonly IProductRepository _repo;
  

        public ProductService(IProductRepository repo)
        {
            _repo = repo;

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
            string rootPath = Directory.GetCurrentDirectory() + "/wwwroot";

            string fileName = await FileManager.UploadAsync(dto.ImgUrl, rootPath);
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                ImgUrl = fileName,
                About=dto.About,
                CategoryId = dto.CategoryId,
                Stock=dto.Stock,

            };
            await _repo.CreateAsync(product);
            await _repo.SaveAsync();
        }

        public async Task UpdateAsync(Guid id, UpdateProductDto dto)
        {
            var product = await _repo.GetByIdAsync(id);

            if (product == null) throw new Exception("Product not found");
            

            string rootPath = Directory.GetCurrentDirectory() + "/wwwroot";

            if (dto.ImgUrl != null)
            {
                // köhnə sil
                FileManager.Delete(rootPath, product.ImgUrl);

                // yenini əlavə et
                product.ImgUrl = await FileManager.UploadAsync(dto.ImgUrl, rootPath);
            }

           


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
  

            string rootPath = Directory.GetCurrentDirectory() + "/wwwroot";

            FileManager.Delete(rootPath, product.ImgUrl);

            await _repo.DeleteAsync(product);
            await _repo.SaveAsync();
        }

       
    }
}
