using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using App.Core.Entities;
using App.DAL.Persistance;
using App.DAL.Repositories.Abstracts;
using Microsoft.EntityFrameworkCore;

namespace App.DAL.Repositories.Concretes
{
    public class UserSessionRepository : IUserSessionRepository
    {
        private readonly AppDbContext _context;

        public UserSessionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserSession> GetByIdAsync(Guid id)
        {
            // Sessiyanı ID-yə görə gətiririk, istəsən .Include(s => s.User) əlavə edə bilərsən
            return await _context.UserSessions
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<UserSession>> GetByUserIdAsync(Guid userId)
        {
            // Bir istifadəçinin bütün aktiv cihazlarını/sessiyalarını görmək üçün
            return await _context.UserSessions
                .Where(s => s.UserId == userId)
                .ToListAsync();
        }

        public async Task CreateAsync(UserSession session)
        {
            await _context.UserSessions.AddAsync(session);
        }

        public async Task DeleteAsync(UserSession session)
        {
            _context.UserSessions.Remove(session);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

       
    }
}