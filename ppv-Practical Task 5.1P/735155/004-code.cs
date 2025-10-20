using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_5._1P_Q5
{
    internal class Class1
    {
        public static void MethodToBeOverloaded(string name)
        {
            Console.WriteLine("Name : " + name);
        }
        public static void MethodToBeOverloaded(string name, int age)
        {
            Console.WriteLine("Name : " + name + "\nAge" + age);
        }
    }
}
