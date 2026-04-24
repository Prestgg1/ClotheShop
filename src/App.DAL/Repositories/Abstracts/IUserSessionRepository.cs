using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using App.Core.Entities; // UserSession modelinin burada olduğunu fərz edirəm

namespace App.DAL.Repositories.Abstracts
{
    public interface IUserSessionRepository
    {
        Task<UserSession> GetByIdAsync(Guid id);
        Task CreateAsync(UserSession session);
        Task DeleteAsync(UserSession session);
        Task SaveAsync();
    }
}