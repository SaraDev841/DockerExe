using FinalProject.BLL.Interfaces;
using FinalProject.Models;
using FinalProject.Models.DTO;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FinalProject.DAL.Interfaces;
using BCrypt.Net;
using AutoMapper;

namespace FinalProject.BLL
{
    public class AuthService : IAuthService
    {
        private readonly IConfiguration _config;
        private readonly IAuthDAL _authDAL;
        private readonly IMapper _mapper;
        public AuthService(IConfiguration config, IAuthDAL authDAL, IMapper mapper)
        {
            _config = config;
            _authDAL = authDAL;
            _mapper = mapper;
        }
        public async Task<string> Login(LoginDTO login)
        {
            var user = await _authDAL.Login(login);
            if (user == null  || !BCrypt.Net.BCrypt.Verify(login.Password, user.HashedPassword)) 
                throw new UnauthorizedAccessException();
            else
                return GenerateJwtToken(user);
        }

        public async Task Register(RegisterDTO register)
        {
           await _authDAL.Register( _mapper.Map<User>(register));
        }


        private string GenerateJwtToken(User user)
        {
            var claims = new[]
            {
                new Claim("id", user.Id.ToString()),
                new Claim("email", user.Email),
                new Claim("name", user.Name),
                new Claim("userName", user.UserName),
                new Claim("role", user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(
                    double.Parse(_config["Jwt:ExpireMinutes"])),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


    }
}
