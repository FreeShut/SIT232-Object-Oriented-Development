using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sit_232_2._1P
{
   
    class Mobile
    {
        private String accType, device, number;
        private double balance;

        private const double CALL_COST = 0.245;
        private const double TEXT_COST = 0.070;

        public Mobile(String accType, String device, String number, double balance)
        {
            this.accType = accType;
            this.device = device;
            this.number = number;
            this.balance = 0.00;
        }
        //Accessor Methods
        public String getAccType()
        {
            return this.accType;
        }
        public String getDevice()
        {
            return this.device;
        }
        public String getNumber()
        {
            return this.number;
        }
        public String getBalance()
        {
            return this.balance.ToString("C");
        }
        //Second condition
        public void setAccType(string accType)
        {
            this.accType=accType;
        }
        public void setDevice(string device)
        {
            this.device=device;
        }
        public void setNumber(string number)
        {
            this.number=number;
        }
        public void setBalance(double balance)
        {
            this.balance = balance;
        }
        //third condition
        public void addCredit(double amount)
        {
            this.balance += amount;
            Console.WriteLine("Credit added successfully. New balance : " + getBalance());
        }
        public void makeCall(int minutes)
        {
            double cost = minutes * CALL_COST;
            this.balance -= cost;
            Console.WriteLine("Call made . New balance : " + getBalance());
        }
        public void sendText(int numTexts)
        {
            double cost = numTexts * CALL_COST;
            this.balance -= cost;
            Console.WriteLine("Text Sent. New balance : " + getBalance());
        }
        
    }
    // my condition
    class new_user
    {
        private double my_balance;
        private const double CALLCOST = 0.300;
        private const double TEXTCOST = 0.050;
        public new_user(double my_balance)
        {
            this.my_balance = 20.00;
        }
        public String my_balanc()
        {
            return this.my_balance.ToString("C");
        }
        public void Credit(double amount)
        {
            this.my_balance += amount;
            Console.WriteLine("Credit added successfully. New balance : " + my_balanc());
        }
        public void makeCall(int minutes)
        {
            double cost = minutes * CALLCOST;
            this.my_balance -= cost;
            Console.WriteLine("Call made . New balance : " + my_balanc());
        }
        public void sendText(int numTexts)
        {
            double cost = numTexts * CALLCOST;
            this.my_balance -= cost;
            Console.WriteLine("Text Sent. New balance : " + my_balanc());
        }
        


    }
}
