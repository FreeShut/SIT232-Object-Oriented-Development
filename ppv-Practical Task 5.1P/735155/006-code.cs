using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_5._1P_Q6
{
   
        public class ClassA
        {
            private int i = 10;
            
            public int Sum(int j)
            {
                return i + j;
            }
            public int Product(int j)
            {
                return i * j;
            }
            public virtual double Diveision(int j)
            {
                return i / j;
            }

        }

        public class ClassB : ClassA
        {
            int i = 10;
            public override double Diveision(int j)
            {
                return base.Diveision(j);
            }
            public void PrintResults(int j)
            {
                Console.WriteLine("i : {0}",i);
                Console.WriteLine("Sum(j): {0}", Sum(j));
                Console.WriteLine("Product(j): {0}", Product(j));
                Console.WriteLine("Division(j): {0}", Diveision(j));
            }
        }
    
}
