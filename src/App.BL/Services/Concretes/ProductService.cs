using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using App.DAL.Repostories.Concretes;
using App.DAL.Repostories.Interfaces;

namespace App.BL.Services.Concretes
{
    public class ProductService : IProductService
    {
        private readonly IRepostory<ProductDto> _repostory;
        public ProductService(IRepostory<ProductDto> repostory)
        {
            _repostory= repostory;
        }
        public void CreateProduct(ProductDto productdto)
        {
            _repostory.Create(productdto);
            _repostory.Save();
        }

        public void DeleteProduct(Guid id)
        {
            var model =_repostory.GetById(id);
            if (model is null)
            {
                throw new Exception();
            }
            _repostory.Delete(model);
        }

        public ProductDto GetProductById(Guid id)
        {
            return _repostory.GetById(id);
        }

        public List<ProductDto> GetProducts()
        {
         return _repostory.GetAll().ToList();
        }

        public void UpdateProduct(Guid id, ProductDto product)
        {
            var model = _repostory.GetById(id);
            if (model is null)
            {
                throw new Exception();
            }
            model.About = product.About;
            model.Price = product.Price;
            model.Titke = product.Titke;
            _repostory.Save();
        }
    }
}
