using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.Data.AppMetaData
{
    public static  class Router
    {
        public const string root = "Api";
        public const string version = "v1";
        public const string Rule = root + "/" + version + "/";
        public static class Member
        {
            public const string prefix = Rule  + "Member";
            public const string List = prefix + "List";
            public const string GetById = prefix + "{Id}";
            public const string Create = prefix + "Create";
            public const string Delete = prefix + "{Id}";
            public const string Update = prefix + "Update";

        }
        public static class Subscription
        {
            public const string prefix = Rule + "Subscriptions";
            public const string List = prefix + "List";
            public const string GetById = prefix + "{Id}";
            public const string Create = prefix + "Create";
            public const string Delete = prefix + "{Id}";
            public const string Update = prefix + "Update";

        }
        public static class Trainer
        {
            public const string prefix = Rule + "Trainers";
            public const string List = prefix + "List";
            public const string GetById = prefix + "{Id}";
            public const string Create = prefix + "Create";
            public const string Delete = prefix + "{Id}";
            public const string Update = prefix + "Update";

        }
        public static class Attendance
        {
            public const string prefix = Rule + "Attendance";
            public const string CheckIn = prefix + "CheckIn";
            public const string CheckOut = prefix + "CheckOut";
         

        }
        public static class Auth
        {
            public const string prefix = Rule + "Auth/";

            public const string Register = prefix + "Register";
            public const string Login = prefix + "Login";
        }
    }
}
