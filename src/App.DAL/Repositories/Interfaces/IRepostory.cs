using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App.DAL.Repositories.Interfaces
{
    public interface IRepostory<T>
    {
        public void Create(T entity);
        public void Update(Guid id, T entity);
        public void Delete(T entity);
        public void Save();
        IQueryable<T> GetAll();
        T GetById(Guid id);
    }
}
