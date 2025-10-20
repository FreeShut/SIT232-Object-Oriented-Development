using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_2._1P_activity_4
{
    internal class Car
    {
        private double cost_per_litre_of_petrol = 1.385;
        private double fuel_in_tank = 0, Convert_litres,spend_of_fuel;
        private double miles = 0;
        

        public Car( double fuel_in_tank, double miles)
        {
            this.fuel_in_tank = fuel_in_tank;
            this.miles = miles;

        }
        public double getFuel()
        {
            return this.fuel_in_tank;
            
        }//how much left in tank

        public double getTotalMiles()
        {
            return this.miles;
            
        }//how long did it drived
        public double printFuelCost()
        {
           return fuel_in_tank * cost_per_litre_of_petrol;
        }//the money it spend in dollars

        public void setTotalMiles(double miles)
        {
            this.miles = miles;

        }//update how long it drived

        public void addFuel(double amount)
        {
            fuel_in_tank += amount; 
            Console.WriteLine("the fuel need to add are : ");
        }//how much should add and what is cost?


        double calcCost()
        {
            return this.calcCost();
        }
        public void calcCost(double total)
        {
            
            spend_of_fuel = total * cost_per_litre_of_petrol;
            Console.WriteLine("the fuel cost is  :" + total); 
        }//fuel cost

        public void caonverTolitres(double convert_Litres)
        {
            this.Convert_litres = convert_Litres * 4.546;
            Console.WriteLine("the fuel convert to litres is :" + convert_Litres + "L");
        }//convert to litres

        public void drive(double distance)
        {
            double average_cost_of_fuel;
            Console.WriteLine("the total distance is : " + getTotalMiles() + "km");

            average_cost_of_fuel = distance / fuel_in_tank;
            Console.WriteLine("the cost of fuel for 1km is :  " + average_cost_of_fuel + "dollor");

            

           
        }
       
    }
}
