using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.Core.Entities;

namespace App.BL.Services.Interfaces
{
    public interface ICategoryService
    {
        public List<CategoryDto> GetCategories();
        public CategoryDto GetCategoryById(Guid id);
        public void CreateCategory(CategoryDto category);
       
        public void UpdateCategory(Guid id, CategoryDto category);
        public void DeleteCategory(Guid id);
    }
}
