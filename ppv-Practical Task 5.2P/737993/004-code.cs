using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_5._2P
{
    internal class Account 
    {
        private decimal _balance, _current_balance;
        private string _name;

        public Account(String name, decimal balance) 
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
            get { return this._balance; }
            set { this._balance = value; }
        }
        public decimal CurrentBalance
        {
            get { return _current_balance; }
        }
        public Boolean Deposit(decimal amount)
        {
            if (amount >= 0)
            {
                _balance += amount;
                Console.WriteLine("you have deposit : " + amount);
                Console.WriteLine("last time balance is : " + _balance);
                Console.WriteLine("username : " + Name);
                return true;
            }
            else
            {
                return false;
            }
        }
        //public void Deposit(decimal amount)
        //{
        //    _balance += amount;
        //    Console.WriteLine("you have deposit : " + amount);
        //}

        public Boolean Withdraw(decimal amount)
        {
            if (_balance >= amount)
            {
                this._balance -= amount;
                Console.WriteLine("you have Withdraw : " + amount);
                Console.WriteLine("last time  balance is : " + _balance);
                Console.WriteLine("username : " + Name);
                return true;
            }
            else
            {
                return false;
            }
        }
        //public void DoWithdraw(decimal amount)
        //{
        //    _balance -= amount;
        //    Console.WriteLine("you have Withdraw : " + amount);
        //}

        //public Boolean Print(decimal amount)
        //{
        //    _current_balance = amount;
        //    Console.WriteLine("the total balance is : " + this._balance.ToString("C"));
        //    Console.WriteLine("username : " + Name);
        //    return true;
        //}
        public void Print(decimal amount)
        {
            _current_balance = amount;
            Console.WriteLine("the total balance is : " + _balance);
            Console.WriteLine("username : " + Name);
        }

    }
}
