using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Data.Models
{
    public  class Attendance
    {
        public int Id { set; get; }
        public DateTime ChickIn { set; get; }
        public DateTime ?ChickOut { set; get; }
        public int MemberId { set; get; }
        public Member Member { set; get; }

    }
}
