using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_2._2P_Q1
{
    internal class Account 
    {
        private decimal _balance, _current_balance;
        private string _name;

        public Account(String name, decimal balance) //: base(name , balance)
        {
            _name = name;
            _balance = balance;
            
        }
        public string Name
        {
            get { return _name; }
        }
        public decimal Balance
        {
            get { return _balance; }
        }
        public decimal CurrentBalance
        {
            get { return _current_balance; }
        }
        public void Deposit(decimal amount)
        {
            _balance += amount;
            Console.WriteLine("you have deposit : " + amount);
        }
        public void Withdraw(decimal amount)
        {
            _balance -= amount;
            Console.WriteLine("you have Withdraw : " + amount);
        }

        public void Print(decimal amount)
        {
            _current_balance = amount;
            Console.WriteLine ("name of the account " + _name  + 
                 "current balance : " + _current_balance);
        }
        

    }
}
