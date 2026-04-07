using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.Core.Entities;

namespace App.BL.Services.Interfaces
{
    public interface IProductService
    {
        public List<Product> GetProducts();
        public Product GetProductById(Guid id);
        public void CreateProduct(Product productdto);
        public void UpdateProduct(Guid id,Product product);
        public void DeleteProduct(Guid id);
    }
}
