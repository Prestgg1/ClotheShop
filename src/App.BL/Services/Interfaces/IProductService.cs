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
        public List<ProductDto> GetProducts();
        public ProductDto GetProductById(Guid id);
        public void CreateProduct(ProductDto productdto);
        public void UpdateProduct(Guid id,ProductDto product);
        public void DeleteProduct(Guid id);
    }
}
