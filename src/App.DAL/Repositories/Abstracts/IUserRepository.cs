using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;

namespace App.DAL.Repositories.Abstracts
{
    public interface IUserRepository
    {

        Task<List<User>> GetAllAsync();
        Task AddAsync(User user);
        Task<User> GetByUsernameAsync(string username);
        Task<User> GetByIdAsync(Guid id);
        Task UpdateAsync(User user);
        Task<User> GetByEmailAsync(string email);
        Task DeleteAsync(User user);

    }
}
