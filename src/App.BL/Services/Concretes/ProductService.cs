using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using App.DAL.Repositories.Interfaces;

namespace App.BL.Services.Concretes
{
    public class ProductService : IProductService
    {
        private readonly IRepostory<Product> _repostory;
        public ProductService(IRepostory<Product> repostory)
        {
            _repostory = repostory;


        }
        public void CreateProduct(ProductDto productdto)
        {
            var product = new Product
            {
                Id = Guid.NewGuid(),
                Title = productdto.Title,
                Stock = productdto.Stock,
                Price = productdto.Price,
                About = productdto.About,
                CategoryId = productdto.CategoryId,
                CreateOn = DateTime.Now,
                UpdateOn = DateTime.Now,
                IsActive = true,
                IsDeleted = false
            };
            _repostory.Create(product);
            _repostory.Save();
        }

        public void DeleteProduct(Guid id)
        {
            var model = _repostory.GetById(id);
            if (model is null)
            {
                throw new Exception();
            }
            _repostory.Delete(model);
        }

        public List<ProductDto> GetProducts()
        {
            var categories = _repostory.GetAll().ToList();
            return categories.Select(c => new ProductDto
            {
                Title = c.Title,
                Stock = c.Stock,
                Price = c.Price,
                About = c.About,
                CategoryId = c.CategoryId
                
              
            }).ToList(); ;
        }

        public ProductDto GetProductById(Guid id)
        {
            var product = _repostory.GetById(id);
            return new ProductDto
            {
                Title = product.Title,
                Stock = product.Stock,
                Price = product.Price,
                About = product.About,
                CategoryId = product.CategoryId
            };
        }

        public void UpdateProduct(Guid id, ProductDto product)
        {
            var model = _repostory.GetById(id);
            if (model is null)
            {
                throw new Exception();
            }
            model.About = product.About;
            model.CategoryId = product.CategoryId;
            model.Stock = product.Stock;
            model.Price = product.Price;
            model.Stock=product.Stock;
            _repostory.Save();
        }
    }
}
