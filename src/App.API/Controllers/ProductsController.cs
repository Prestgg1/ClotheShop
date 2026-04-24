using App.BL.DTOs;
using App.BL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [Route("api/admin/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductsController(IProductService productService)
        {

            _productService = productService;
        }



        [HttpGet]
        public IActionResult GetAll()
        {

            return Ok(_productService.GetProducts());
        }
        [HttpGet("GetById")]
        public IActionResult GetById(Guid id)
        {
            return Ok(_productService.GetProductById(id));

        }

        [HttpPost]
        public IActionResult Create(ProductDto product)
        {


            _productService.CreateProduct(product);
            return Ok();
        }
        [HttpPut]
        public IActionResult Update(Guid id, ProductDto product)
        {
            _productService.UpdateProduct(id,product);
            return Ok();
        }


        [HttpDelete]
        public IActionResult Delete(Guid id)
        {


            _productService.DeleteProduct(id);
            return Ok();


        }
    }
}

