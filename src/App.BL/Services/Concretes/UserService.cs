using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.BL.Services.Abstracts;
using App.Core.Entities.Common;
using App.Core.Enums;
using App.DAL.Repositories.Abstracts;

namespace App.BL.Services.Concretes
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var isExist = await _userRepository.IsExistAsync(dto.Username);

            if (isExist)
                throw new Exception("Username already exists");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password),
                Role = UserRole.User
            };

            await _userRepository.AddAsync(user);
        }

        public async Task<User> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByUsernameAsync(dto.Username);

            if (user == null)
                throw new Exception("User not found");

            if (user.PasswordHash != HashPassword(dto.Password))
                throw new Exception("Incorrect password");

            return user;
        }

        private string HashPassword(string password)
        {
            return password; 
        }
    }
}
