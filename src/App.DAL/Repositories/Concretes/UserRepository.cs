using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.Core.Entities.Common;
using App.Core.Entities;
using App.DAL.Persistance;
using App.DAL.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.Repositories.Concretes
{
    public class UserRepository:IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> IsExistAsync(string username)
        {
            return await _context.Users.AnyAsync(x => x.Username == username);
        }

    }
}
