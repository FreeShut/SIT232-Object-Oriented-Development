// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;
namespace C
{
    internal class A
    {
        static void Main(string[] args)
        {
            double sum =0;
            double average;
            int upperbound = 100;

            //for (double number = 1; number <= upperbound; number++)
            //{
            //  sum += number;
            //}

            //int number = 1;
            //while(number <= upperbound)
            //{
            //   sum += number;
            // number++;
            //}

            int number = 1;
            do
            {
                sum += number;
                number++;
            } while (number <= 100);
            average = sum / upperbound;
            Console.WriteLine("The sum is : " + sum);
            Console.WriteLine("and the average is : " + average);
            Console.WriteLine("Current number is : " + number + "the sum is : " + sum);
        }
    }
}
