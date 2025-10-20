// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
    namespace B
{
    internal class DoCasting
    {
        static void Main(string[] args)
        {
            int sum = 17;
            int count = 5;
            int intAverage;
            double doubleAverage;

           doubleAverage = (double)sum / count;
            //intAverage = sum / count;
            // intAverage = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("the average is : " + intAverage);
            Console.WriteLine("the average is : " + doubleAverage);
        }
        

        

        
        
    }
}
