// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;
namespace SIT232_2._1P_activity_4
{
    internal class uh
    {
        static void Main(string [] args)
        {
            Car Jack = new(10,200);

            Console.WriteLine("the amount fuel left : " + Jack.getFuel() + "L");
            Console.ReadLine();

            Console.WriteLine("how long left ? " + Jack.getTotalMiles() + "km");
            Console.ReadLine();

            Jack.setTotalMiles(200);

            Jack.drive(50);



            Console.WriteLine("the amount cost : " + Jack.printFuelCost() + "dollor");
            
            
           
            
            Jack.calcCost(10);
            Jack.caonverTolitres(45);
            
            Jack.addFuel(Jack.getFuel());
            int a = Convert.ToInt32(Jack.getFuel());
            Console.WriteLine(a);
            Console.ReadLine();

        }
    }
}
