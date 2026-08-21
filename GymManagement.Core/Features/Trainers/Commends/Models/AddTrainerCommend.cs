using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Trainers.Commends.Models
{
    public class AddTrainerCommend:IRequest<Response<string>>
    {
        public AddTrainerCommend(string fullName, string? email, string phoneNumber, string specialization, decimal salary)
        {
            FullName = fullName;
            Email = email;
            PhoneNumber = phoneNumber;
            Specialization = specialization;
            Salary = salary;
        }

        public string FullName { get; set; }
        public string? Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Specialization { get; set; }
        public decimal Salary { get; set; }
    }
}
