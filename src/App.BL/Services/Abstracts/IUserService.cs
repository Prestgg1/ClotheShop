using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using App.BL.DTOs;
using App.Core.Entities.Common;

namespace App.BL.Services.Abstracts
{
    public interface IUserService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<User> LoginAsync(LoginDto dto);
        Task UpdateAsync(Guid userId, UpdateProfileDto dto);
        Task DeleteAsync(Guid id);
    }
}
