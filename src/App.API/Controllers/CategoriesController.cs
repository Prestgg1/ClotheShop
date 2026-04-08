using App.BL.DTOs;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace App.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        public CategoriesController(ICategoryService categoryService)
        {

            _categoryService = categoryService;
        }



        [HttpGet]
        public IActionResult GetAll()
        {

            return Ok(_categoryService.GetCategories());
        }
        [HttpGet("GetById")]
        public IActionResult GetById(Guid id)
        {
            return Ok(_categoryService.GetCategoryById(id));

        }

        [HttpPost]
        public IActionResult Create(CategoryDto category)
        {
            

            _categoryService.CreateCategory(category);
            return Ok();
        }
        [HttpPut]
        public IActionResult Update(Guid id, CategoryDto category)
        {
            _categoryService.UpdateCategory(id, category);
            return Ok();
        }

   
        [HttpDelete]
        public IActionResult Delete(Guid id)
        {
            
            
                _categoryService.DeleteCategory(id);
                return Ok();
            
        
        }
    }
}
