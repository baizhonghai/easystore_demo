using ECommerce.Data;
using ECommerce.DTOs;
using ECommerce.Models;
using BCrypt.Net;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Services
{
    public class UserService
    {
        private readonly ECommerceDbContext _db;

        public UserService(ECommerceDbContext db)
        {
            _db = db;
        }

        // 注册
        public User Register(UserRegisterDto dto)
        {
            if (_db.Users.Any(u => u.Email == dto.Email))
                throw new Exception("Email 已存在");

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = hashedPassword
            };

            _db.Users.Add(user);
            _db.SaveChanges();
            return user;
        }

        // 登录
        public User Login(UserLoginDto dto)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == dto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.Password))
                return null;

            return user;
        }
    }
}
