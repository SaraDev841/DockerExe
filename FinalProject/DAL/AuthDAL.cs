using FinalProject.DAL.Interfaces;
using FinalProject.Models;
using FinalProject.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.DAL
{
    public class AuthDAL : IAuthDAL
    {
        private readonly CheineseSaleContext _context;

        public AuthDAL(CheineseSaleContext context)
        {
            _context = context;  
        }

        public async Task<User?> Login(LoginDTO login)
        {
           return await _context.User.FirstOrDefaultAsync(u=>u.UserName == login.UserName);
        }

        public async Task Register(User user)
        {
            _context.User.Add(user);
            await _context.SaveChangesAsync();
        }
    }
}
