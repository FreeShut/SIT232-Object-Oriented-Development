using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT_232_6._1P
{
    internal class Bird_class
    {
        public string name { get; set; }

        public Bird_class()
        {
            this.name = name;
        }

        public virtual void fly()
        {
            Console.WriteLine("Flap,Flap,Flap");
        }

        public override string ToString()
        {
            return "A bird called : " + name;
        }
    }
}
