using GymManagement.Core.Bases;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Members.Commends.Models
{
    public class UpdateMemberCommends:IRequest<Response<string>>
    {
        public UpdateMemberCommends(string fullName, string? email, string? address, string phoneNumber, DateTime joinDate, int id)
        {
            FullName = fullName;
            Email = email;
            Address = address;
            PhoneNumber = phoneNumber;
            JoinDate = joinDate;
            Id = id;
        }
        public int Id { set; get; }
        [Required]
        public string FullName { set; get; }
        [EmailAddress]
        public string? Email { set; get; }
        public string? Address { set; get; }
        [Required]
        public string PhoneNumber { set; get; }
        [Required]
        public DateTime JoinDate { set; get; }
    }
}
