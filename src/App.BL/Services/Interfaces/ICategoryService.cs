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
        public List<Category> GetCategories();
        public Category GetCategoryById(Guid id);
        public void CreateCategory(Category category);
        public void UpdateCategory(Guid id, Category category);
        public void DeleteCategory(Guid id);
    }
}
