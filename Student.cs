using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba10_home_c
{
    internal class Student : IPerson
    {
        public string Name { get; set; }   
        public int Age { get; set; }
        public string Group { get; set; }
        public void  GetDescription()
        {
            Console.WriteLine($"{Name} {Age} {Group}");
        }
    }
}
