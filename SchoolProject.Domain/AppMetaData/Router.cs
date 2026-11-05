using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.Domain.AppMetaData
{
    public static class Router
    {
        public const string root = "Api";
        public const string version = "V1";
        public const string Rule = root + "/" + version + "/";

        public static class StudentRouting
        {
            public const string Prefix = Rule + "Student" + "/";
            public const string List = Prefix + "List";
            public const string GetByID = Prefix + "{id}";
            public const string Create = Prefix +"Create";


        }

    }
}
