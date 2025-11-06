using AppProduct.Dtos.Auth;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Authorization;
using Volo.Abp.Identity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.Security.Claims;
using Volo.Abp.Uow;
using Volo.Abp.Users;
namespace AppProduct.Service
{
    [UnitOfWork]
    public class AuthService : ApplicationService
    {

        private readonly IdentityUserManager _userManager;
        private readonly IPermissionManager _permissionManager;
        private readonly IConfiguration _configuration;

        public AuthService(
            IdentityUserManager userManager,
            IPermissionManager permissionManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _permissionManager = permissionManager;
            _configuration = configuration;
        }

        public async Task<string> LoginAsync(LoginInputDto input)
        {
            var user = await _userManager.FindByNameAsync(input.UserName);
            if (user == null || !await _userManager.CheckPasswordAsync(user, input.Password))
            {
                throw new UserFriendlyException("Username hoặc password không đúng");
            }

            // Lấy permission của user
            var permissions = await _permissionManager.GetAllForUserAsync(user.Id);

            // Tạo claims
            var claims = new List<Claim>
{
    new Claim(AbpClaimTypes.UserId, user.Id.ToString()),
    new Claim(AbpClaimTypes.UserName, user.UserName)
};

            foreach (var perm in permissions)
            {
                claims.Add(new Claim("permission", perm.Name));
            }


            // Lấy key, issuer, audience từ config
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["AuthServer:SecurityKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: _configuration["AuthServer:Issuer"],
                audience: _configuration["AuthServer:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(24),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public async Task<string> RegisterAsync(RegisterDto input)
        {
            var user = await _userManager.FindByNameAsync(input.UserName);
            if (user != null)
            {
                throw new UserFriendlyException("Username already exists");
            }
            var emailUser = await _userManager.FindByEmailAsync(input.Email);
            if (emailUser != null)
            {
                throw new UserFriendlyException("Email already exists");
            }
            var newUser = new IdentityUser(Guid.NewGuid(), input.UserName, input.Email);
            var result = await _userManager.CreateAsync(newUser, input.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                throw new UserFriendlyException(errors);
            }
            return "User registered successfully";
        }


    }
}
