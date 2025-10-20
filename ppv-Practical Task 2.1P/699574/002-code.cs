using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_2._1P_Activity_3
{
    internal class Employee
    {
        private string name;
        private double salary;
       

        public Employee(string employeeName, double currentSalary)
        {
            this.name = employeeName;
            this.salary = currentSalary;
            
        }
        //methord
        public string getName()
        {
            return this.name;
        }
        public string getSalary()
        {
            return this.salary.ToString("C");
        }
        public void raiseSalary(double amount)
        {
            double A;
            A = Convert.ToDouble(Console.ReadLine());
            
            this.salary = salary * (1 + A) + amount; 
            Console.WriteLine("Your current balance after raised is  : " + getSalary());
        }
        public void TAX(double total)
        {
            if (total < 18200)
            {
                total = this.salary;
                Console.WriteLine("After paying tax, your current amount is  : " + total);
            }
            else if (total > 18201 & total < 37000)
            {

                total = this.salary - (this.salary - 18200) * 0.19;
                Console.WriteLine("After paying tax, your current amount is  : " + total);
            }
            else if (total > 37001 & total < 90000)
            {
                total = this.salary - (this.salary - 37000) * 0.325 + 3572;
                Console.WriteLine("After paying tax, your current amount is  : " + total);
            }
            else if (total > 90001 & total < 180000)
            {
                total = this.salary - (this.salary - 90000) * 0.37 + 20797;
                Console.WriteLine("After paying tax, your current amount is  : " + total);
            }
            else if (total >= 180000)
            {
                total = this.salary - (this.salary - 180000) * 0.45 + 54096;
                Console.WriteLine("After paying tax, your current amount is  : " + total);
            }
            
        }
           
        
        
        
        
    }
}
