// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
using System;
namespace B
{
    internal class Haha
    {
        static void Main(string[] args)
        {
           
            int nub;
            Console.WriteLine(" enter a number pls : ");
            nub = Convert.ToInt32(Console.ReadLine());

            for (int number = 1; number <= nub; number ++)
            {

                if (number % 4 == 0 & number % 5 != 0)
                {
                    Console.WriteLine("This number can be divisible by 4 but can't divisble by 5 . ");
                }
                //else if (nub != number)
                //{
                //    Console.WriteLine("this number can't be divisible by 4 . " );
                //}
                else if (number % 5 == 0)
                {
                    Console.WriteLine("this number can be divisible by 5 .");
                }
                else
                {
                    Console.WriteLine("This number can't be divisible by 4 and  5 .");
                }
                 
              Console.WriteLine(number);
            }
           
       
           
        }
    }
}