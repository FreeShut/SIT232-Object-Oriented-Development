using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT_232_6._1P
{
    //public class Duck_class
   // {
        //public string name { get; set; }
        //public double size { get; set; }
        //public string kind { get; set; }
        class Duck : Bird_class
        {
        public string name { get; set; }
        public double size { get; set; }
            public string kind { get; set; }
            public override string ToString()
            {
                return "A duck named : " + name + " is a " + size
                    + " inch" + kind;
            }
        }
    //}
}
