using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;
using App.DAL.Repostories.Interfaces;

namespace App.DAL.Repostories.Concretes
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
            throw new NotImplementedException();
        }

        public IQueryable<T> GetAll()
        {
            throw new NotImplementedException();
        }

        public T GetById(Guid id)
        {
            throw new NotImplementedException();
        }

        public void Save()
        {
            throw new NotImplementedException();
        }

        public void Update(Guid id, T entity)
        {
            throw new NotImplementedException();
        }
    }
}
