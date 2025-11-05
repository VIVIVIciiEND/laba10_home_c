using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace laba10_home_c
{
    internal class Teacher : IPerson
    {
        public string Name { get; set; }
        public string Departments { get; set; }
        public void GetDescription()
        {
            Console.WriteLine($"{Name} {Departments}");
        }
    }
}
