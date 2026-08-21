using GymManagement.Data.Models;
using GymManagement.Infrastructure.Interfaces;
using GymManagement.Infrastructure.Repositories;
using GymManagement.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Services.Services
{
    public class TrainerServices : ITrainerServices
    {
        private readonly ITrainerRepository _trainerRepository;

        public TrainerServices(ITrainerRepository trainerRepository)
        {
            _trainerRepository = trainerRepository;
        }

        public async Task<string> CreateTrainerAsync(Trainer trainer)
        {
            await _trainerRepository.AddAsync(trainer);
            return "Success";
        }

        public async Task<string> DeletTrainerAsync(int Id)
        {
            var trainerDb = await _trainerRepository.GetByIdAsync(Id);
            if (trainerDb == null)
            {
                return "Not Found";
            }
            await _trainerRepository.DeleteAsync(trainerDb);
            return "Seccess";
        }

        public async Task<List<Trainer>> GetAllTrainerAsync()
        {
            return await _trainerRepository.GetAllTrainers();
        }

        public async Task<Trainer> GetTrainerByIdAsync(int Id)
        {
            var trainerDb = await _trainerRepository.GetByIdAsync(Id);
           
            return trainerDb;
        }

        public async  Task<string> UpdateTrainerAsync(Trainer trainer)
        {
            var trainerDb = await _trainerRepository.GetByIdAsync(trainer.Id);
            if (trainerDb == null)
            {
                return "Not Found";
            }
            trainerDb.FullName = trainer.FullName;
            trainerDb.PhoneNumber = trainer.PhoneNumber;
            trainerDb.Salary = trainer.Salary;
            trainerDb.Specialization = trainer.Specialization;
            trainerDb.Email = trainer.Email;
            await _trainerRepository.UpdateAsync(trainerDb);
            return "Success";
        }
    }
}
