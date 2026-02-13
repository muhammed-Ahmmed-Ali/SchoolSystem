using School.data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.data.AppMetaData
{
    public static class Router
    {
        public static class StudentRoute
        {
           
              public const string list =  "Students";
              public const string separatestudent =  "{id}";
            public const string Create = "Add";

        }
    }
    
}
