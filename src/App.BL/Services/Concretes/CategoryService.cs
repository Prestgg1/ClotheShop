using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Services.Interfaces;
using App.Core.Entities;
using App.DAL.Repostories.Interfaces;

namespace App.BL.Services.Concretes
{
    public class CategoryService:ICategoryService
    {
        private readonly IRepostory<Category> _repostory;
        public CategoryService(IRepostory<Category> repostory)
        {
            _repostory = repostory;

     
        }

        public void CreateCategory(Category category)
        {
        _repostory.Create(category);
            _repostory.Save();
        }

        public void DeleteCategory(Guid id)
        {
         var model=_repostory.GetById(id);
            if (model is null)
            {
                throw new Exception();
            }
            _repostory.Delete(model);
            

            
        }

        public List<Category> GetCategories()
        {
           return _repostory.GetAll().ToList();
        }

        public Category GetCategoryById(Guid id)
        {
            return _repostory.GetById(id);
        }

        public void UpdateCategory(Guid id, Category category)
        {
            var model=_repostory.GetById(id);
            if(model is null)
            {
                throw new Exception();
            }
            model.Name = category.Name;
            _repostory.Save();
        }
    }
}
