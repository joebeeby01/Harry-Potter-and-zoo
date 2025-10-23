using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooClassLibrary
{
    public class Elf:Animal
    {
        public Elf(string name = "Dobby", string colour = "Green", int age = 200, int limbCount = 4, double earSize = 15.0) 
            : base(name, colour, age, limbCount)
        {
            this.EarSize = earSize;
        }
        public double EarSize { get; set; }

        public string Magic(string magicUsed)
        {
            return $"{Name}, used the spell {magicUsed}!";
        }

        public string IsFree()
        {
            if (Name == "Dobby")
            {
                return "Dobby is free!";
            }
            else
            {
                return $"{Name} is not free.";
            }
        }
    }
}
