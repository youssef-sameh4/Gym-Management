using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Data.Models
{
    public  class Member
    {
        public int Id { set; get; }
        public string FullName { set; get; }
        public string ?Email { set; get; }
        public string ?Address { set; get; }
        public string PhoneNumber { set; get; }
        public DateTime JoinDate { set; get; }
        public ICollection<Subscription> Subscriptions { set; get; }
        public ICollection<Attendance> Attendances { set; get; }
        public int? TrainerId { get; set; }
        public Trainer? Trainer { get; set; }

    }
}
