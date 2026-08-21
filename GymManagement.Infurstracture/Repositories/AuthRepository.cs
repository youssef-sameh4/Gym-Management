using GymManagement.Data.Models;
using GymManagement.Infrastructure.Context;
using GymManagement.Infrastructure.InfrastructureBases;
using GymManagement.Infrastructure.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Infrastructure.Repositories
{
    public class AuthRepository:  IAuthRepository
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AuthRepository(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {

            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<ApplicationUser?> Login(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
                return null;

            var result = await _userManager.CheckPasswordAsync(user, password);

            if (!result)
                return null;

            return user;
        }

        public async Task<string> Register(
     ApplicationUser applicationUser,
     string password,
     string role)
        {
            var result = await _userManager.CreateAsync(
                applicationUser,
                password);

            if (!result.Succeeded)
            {
                return string.Join(
                    ", ",
                    result.Errors.Select(x => x.Description));
            }

            if (!await _roleManager.RoleExistsAsync(role))
            {
                var roleResult = await _roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!roleResult.Succeeded)
                {
                    return "Failed To Create Role";
                }
            }

            var addRoleResult = await _userManager.AddToRoleAsync(
                applicationUser,
                role);

            if (!addRoleResult.Succeeded)
            {
                return "Failed To Add User To Role";
            }

            return "Success";
        }
    }
}
