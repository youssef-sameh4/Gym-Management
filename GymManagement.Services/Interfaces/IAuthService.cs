using GymManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Interfaces
{
    public interface IAuthService
    {
        Task<string> Register(
       ApplicationUser user,
       string password,
       string role);
        Task<string> Login(string email, string password);
    }
}
