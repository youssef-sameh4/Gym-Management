using GymManagement.Data.Models;
using GymManagement.Infrastructure.Context;
using GymManagement.Infrastructure.InfrastructureBases;
using GymManagement.Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Infrastructure.Repositories
{
    public class TrainerRepository: GenericRepositoryAsync<Trainer>, ITrainerRepository
    {
        private readonly DbSet<Trainer> _trainers;

        public TrainerRepository(AppDbContext context) : base(context)
        {
            _trainers = context.Set<Trainer>();
        }

        public async Task<List<Trainer>> GetAllTrainers()
        {
            return await _trainers.ToListAsync();
        }
    }
}
