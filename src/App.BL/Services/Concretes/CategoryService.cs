using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Services.Abstracts;
using App.Core.Entities;
using App.DAL.Repositories.Abstracts;

namespace App.BL.Services.Concretes
{
    public class CategoryService:ICategoryService
    {
        private readonly ICategoryRepository _repo;

        public CategoryService(ICategoryRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<GetCategoryDto>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();

            return data.Select(x => new GetCategoryDto
            {
                Id = x.Id,
                Name = x.Name
            }).ToList();
        }

        public async Task<GetCategoryDto> GetByIdAsync(Guid id)
        {
            var x = await _repo.GetByIdAsync(id);
            if (x == null) return null;

            return new GetCategoryDto
            {
                Id = x.Id,
                Name = x.Name
            };
        }

        public async Task CreateAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = dto.Name
            };

            await _repo.CreateAsync(category);
        }

        public async Task UpdateAsync(Guid id, UpdateCategoryDto dto)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null) return;

            category.Name = dto.Name;

            await _repo.UpdateAsync(category);
        }

        public async Task DeleteAsync(Guid id)
        {
            var category = await _repo.GetByIdAsync(id);
            if (category == null) return;

            await _repo.DeleteAsync(category);
        }
    }
}
