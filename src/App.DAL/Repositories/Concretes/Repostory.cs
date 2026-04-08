using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;
using App.DAL.Persistance;

using App.DAL.Repositories.Interfaces;

namespace App.DAL.Repositories.Concretes
{
    public class Repostory<T> : IRepostory<T> where T : BaseEntity
    {
        private readonly AppDbContext _context;
        public Repostory(AppDbContext context)
        {
            _context = context;
        }
        public void Create(T entity)
        {
            _context.Set<T>().Add(entity);
        }

        public void Delete(T entity)
        {
            _context?.Set<T>().Remove(entity);
        }

        public IQueryable<T> GetAll()
        {
            return _context.Set<T>().AsQueryable();
        }

        public T? GetById(Guid id)
        {
            return _context.Set<T>().Find(id);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public void Update(Guid id, T entity)
        {
            _context.Set<T>().Update(entity);
        }
    }
}
