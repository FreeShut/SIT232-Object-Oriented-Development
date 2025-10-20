// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;
namespace SIT232_2._1P_Activity_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Employee Jack = new Employee("Jack", 20000);

            Console.WriteLine("Employee name : " + Jack.getName() +
                "\nOriginal Balance : " + Jack.getSalary());

            Console.WriteLine("How much percentage you trying to raise your balance ? ");
            Jack.raiseSalary(0);

            Jack.TAX(20000); 
        }
        
        
    }
}
