using App.BL.DTOs;
using App.BL.Helpers.Exictance;
using App.BL.Services.Abstracts;
using App.Core.Entities.Common;
using App.Core.Enums;
using App.DAL.Repositories.Abstracts;
using System;
using System.IO;
using System.Threading.Tasks;

namespace App.BL.Services.Concretes
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> LoginAsync(LoginDto dto)
        {
            // Useri username ilə tapırıq
            var user = await _userRepository.GetByUsernameAsync(dto.Username);

            if (user == null)
                throw new Exception("User not found");

            // Şifrə yoxlanışı
            if (user.PasswordHash != dto.Password)
                throw new Exception("Wrong password");

            return user;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var existUser = await _userRepository.GetByEmailAsync(dto.Email);

            if (existUser != null)
                throw new Exception("User already exists");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = dto.Password 
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveAsync();
        }

       

        public async Task UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("User not found");

            user.Username = dto.FullName;
           

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveAsync();
        }
    }
}
