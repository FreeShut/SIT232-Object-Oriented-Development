// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;
 namespace A
{
    internal class SwitchStatement
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a number as an integer bteween 1 -> 9  : ");
            int number = Convert.ToInt32(Console.ReadLine());

            switch (number)
            {
                case 1: Console.WriteLine("One");break;
                case 2: Console.WriteLine("Two");break;
                case 3: Console.WriteLine("Three");break;
                case 4: Console.WriteLine("Four");break;
                case 5: Console.WriteLine("Five"); break;
                case 6: Console.WriteLine("Six"); break;
                case 7: Console.WriteLine("Seven"); break;
                case 8: Console.WriteLine("Eight"); break;
                case 9: Console.WriteLine("Nine"); break;


                default: Console.WriteLine("Error: you must enter an integer between 1 and 9 . ");break;
            }
            Console.ReadLine();
        }
    }
}


