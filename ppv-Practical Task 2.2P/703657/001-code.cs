// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;
namespace SIT232_2._2P_Q1
{
    internal class A
    {
        static void Main(string[] args)
        {
            Account Jack = new("Jack", 100);

            Console.WriteLine("account name : " + Jack.Name 
                + " current balance : " + Jack.Balance);
            Console.ReadLine();
            

            Jack.Deposit(10);
            
            Jack.Withdraw(20);

            Jack.Print(Jack.Balance);
            

            

            Console.ReadLine(); 
            






        }
    }
}
