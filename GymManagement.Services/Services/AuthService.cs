using GymManagement.Data.Models;
using GymManagement.Infrastructure.Interfaces;
using GymManagement.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly IJwtService _jwtService;

        public AuthService(
            IAuthRepository authRepository,
            IJwtService jwtService)
        {
            _authRepository = authRepository;
            _jwtService = jwtService;
        }

        public async Task<string> Register(
            ApplicationUser user,
            string password,
            string role)
        {
            return await _authRepository.Register(
                user,
                password,
                role);
        }

        public async Task<string> Login(
            string email,
            string password)
        {
            var user = await _authRepository.Login(
                email,
                password);

            if (user == null)
            {
                return "Invalid Email Or Password";
            }

            return await _jwtService.GenerateToken(user);
        }
    }
}
