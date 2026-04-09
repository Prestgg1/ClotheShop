using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Exceptions;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using App.DAL.Repositories.Interfaces;


namespace App.BL.Services.Concretes
{
    public class CategoryService:ICategoryService
    {
        private readonly IRepostory<Category> _repostory;
        public CategoryService(IRepostory<Category> repostory)
        {
            _repostory = repostory;


        }

        public void CreateCategory(CategoryDto categoryDto)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = categoryDto.Name,
                CreateOn = DateTime.Now,
                UpdateOn = DateTime.Now,
                IsActive = true,
                IsDeleted = false
            };
            _repostory.Create(category);
            _repostory.Save();
        }

        public void DeleteCategory(Guid id)
        {
            var model = _repostory.GetById(id);
            if (model is null)
            {
                throw new NotFoundException<Category>();
            }
            _repostory.Delete(model);

            _repostory.Save();

        }

        public List<CategoryDto> GetCategories()
        {
            var categories = _repostory.GetAll().ToList();
            return categories.Select(c => new CategoryDto
            {
                Name = c.Name
            }).ToList(); ;
        }

        public CategoryDto GetCategoryById(Guid id)
        {
            var category = _repostory.GetById(id);
            if(category is null)
            {
                throw new NotFoundException<Category>();
            }
            return new CategoryDto
            {
                Name = category.Name
            };
        }

        public void UpdateCategory(Guid id, CategoryDto category)
        {
            var model = _repostory.GetById(id);
            if (model is null)
            {
                throw new NotFoundException<Category>();
            }
            model.Name = category.Name;
            _repostory.Save();
        }
      
    }
}
