using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_5._2P
{
    internal class WithdrowTransaction
    {
        private Account _account;
        private Decimal _amount;

        private bool _executed = false;
        private bool _success = false;
        private bool _reversed = false;

        public WithdrowTransaction(Account account, decimal amount)
        {

            this._amount = amount;
            this._account = account;
        }
        public bool executed
        {
            get { return this._executed; }
        }
        public bool success
        {
            get { return this._success; }
        }
        public bool reversed
        {
            get { return this._reversed; }
        }

        
        public void Execute()
        {
            
            try
            {
                if (this._account.Balance < this._amount | executed == true)
                //if(this._account.Withdraw(this._amount) == false)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    //this._account.Balance -= this._amount;

                    _account.Withdraw(this._amount);
                    this._success = true;
                    this._executed = true;
                }
                    
            }
            catch (InvalidOperationException)
            {
                if (this._account.Balance < this._amount)
                {
                    Console.WriteLine("Insufficient funds");
                    this._success = false;
                }
                else if (_executed)
                {
                    Console.WriteLine("The withdral has already been done");
                    this._success = false;
                }
            }

        }

        // bool result = this._account.Withdraw(this.amount);
        // this._executed = true;
        // if(result == false)
        // {
        //     Console.WriteLine("Execute success");
        //     this._success = true;
        // }
        // else
        // {
        //     Console.WriteLine("Execute failed!");
        //     result = true;
        // }

        //return result;



        public void Rollback()
        {

            try
            {
                
                if (success == false & reversed == true)
                {
                    throw new InvalidOperationException();
                }
                if (success == true & reversed == false)
                {
                    //this._account.Balance += this._amount;
                    _account.Deposit(this._amount);
                    this._reversed = true;
                }
            }


            catch (InvalidOperationException)
            {
                if (_success == false)
                {
                    Console.WriteLine("You have not yet withdrawn anything");
                }
                else if (reversed == true)
                {
                    Console.WriteLine("The deposit has already been undone");
                }
            }
        }


        //bool result = this._account.Withdraw(this.amount);
        //this._reversed = true;

        //if(result == false)
        //{
        //    Console.WriteLine("can be reversed.");
        //    this._success = false;
        //}
        //else
        //{
        //    Console.WriteLine("can't be reversed");
        //    result = true;
        //}

        //return result;
    
    //public Boolean Withdraw(decimal amount)
    //{
    //    if (_amount >= amount)
    //    {
    //        this._amount -= amount;
    //        Console.WriteLine("you have Withdraw : " + amount);
    //        Console.WriteLine("current balance is : " + _amount);
    //        Console.WriteLine("username : " + abc);
    //        return true;
    //    }
    //    else
    //    {
    //        return false;
    //    }
    //}

        public void Print()
        {


            if (_success == true & _reversed == false)
            {
                Console.WriteLine("succeed");
                Console.WriteLine("You have take out : " + this._amount);
            }

            else if(_reversed == true)
            {
                Console.WriteLine("reversed succeed, balance remains");
            }
            //try
            //{
            //    Console.WriteLine("Print the current statement? 1 for Yes and 2 for No");
            //    decimal L = Convert.ToDecimal(Console.ReadLine());

            //    if (L == 1)
            //    {
            //        Console.WriteLine("Username : "+ "The current balance is " + _);

            //    }
            //    else if (L == 2)
            //    {
            //        Console.WriteLine("not print statement.");
            //    }


            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.ToString());
            //}
        } 
   }
        
    
}