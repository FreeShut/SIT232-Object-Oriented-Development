using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT_232_6._1P
{
    //public class Penguin_class
    //{
       // public string name { get; set; }
        class Penguin : Bird_class
        {
        public string name { get; set; }
        public override void fly()
            {
                Console.WriteLine(" Penguins cannot fly");
            }

            public override string ToString()
            {
                return "A penguin named" + name;
            }
        }
    //}
}
