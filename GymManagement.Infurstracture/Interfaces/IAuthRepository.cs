using GymManagement.Data.Models;
using GymManagement.Infrastructure.InfrastructureBases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Infrastructure.Interfaces
{
    public  interface IAuthRepository
    {
        Task<string> Register(
      ApplicationUser applicationUser,
      string password,
      string role);

        Task<ApplicationUser?> Login(string email, string password);
    }
}
