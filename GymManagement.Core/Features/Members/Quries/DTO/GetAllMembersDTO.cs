using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Core.Features.Members.Quries.DTO
{
    public  class GetAllMembersDTO
    {
        public int Id { set; get; }
        public string FullName { set; get; }
        public string? Email { set; get; }
        public string? Address { set; get; }
        public string PhoneNumber { set; get; }
        public DateTime JoinDate { set; get; }
    }
}
