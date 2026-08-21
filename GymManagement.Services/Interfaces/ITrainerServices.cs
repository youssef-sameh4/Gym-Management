using GymManagement.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Interfaces
{
    public interface ITrainerServices
    {
        Task<List<Trainer>> GetAllTrainerAsync();
        Task<Trainer> GetTrainerByIdAsync(int Id);
        Task<string> CreateTrainerAsync(Trainer trainer);
        Task<string> UpdateTrainerAsync(Trainer trainer);
        Task<string> DeletTrainerAsync(int Id);
    }
}
