using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba10_home_c
{
    internal class Magazine : IPrintable
    {
        public string Name { get; set; }  
        public int Number { get; set; }
        public void PrintInfo()
        {
            Console.WriteLine($"{Name} {Number}");
        }
    }
}
