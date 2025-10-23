using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZooClassLibrary
{
    public class Penguin:Animal
    {

        public Penguin( string name = "Pingu", string colour = "Red", int age = 5, int limbCount = 2, double quiffLength = 10.0) 
            : base(name, colour, age, limbCount)
            
        {
            this.QuiffLength = quiffLength;
        }
        public double QuiffLength { get; set; }

        public string Waddle(string direction, int wobbleQuotient)
        {
            return $"{Name} is waddling {direction} with a wobble quotient of {wobbleQuotient}.";
        }
    }
}
