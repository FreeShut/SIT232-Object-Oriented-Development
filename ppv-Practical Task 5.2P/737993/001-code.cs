using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_5._2P
{
    internal class DepositTransaction
    {
        private Account _account;
        private decimal _amount;
        private bool _executed = false;
        private bool _success = false;
        private bool _reversed = false;

        public bool Executed
        {
            get { return this._executed; }
        }
        public bool Success
        {
            get { return this._success; }
        }
        public bool Reversed
        {
            get { return this._reversed; }
        }
        public DepositTransaction(Account account, decimal amount)
        {

            this._amount = amount;
            this._account = account;
        }
        
        public void Execute()
        {
            try
            {
                if (this._amount < 0 | Executed == true)
                //if(this._account.Deposit(this._amount) == true)
                {
                    throw new InvalidOperationException();
                }
                else
                {
                    
                    //this._account.Balance += this._amount;
                    _account.Deposit(this._amount);
                    this._success = true;
                    this._executed = true;
                }
            }


            catch (Exception ex)
            {
                if (this._amount < 0)
                {
                    Console.WriteLine("you can't do that.");
                    Console.WriteLine(ex.ToString());
                    this._success = false;
                }
                else if (Executed)
                {
                    Console.WriteLine("Deposit succeed");
                    this._success = false;
                }
            }


        }


            //bool result = this._account.Deposit(this._amount);

            //this._executed = true;
            //if (result == true)
            //{
            //    Console.WriteLine("Execute success");
            //    this._success = true;
            //}
            //else
            //{
            //    Console.WriteLine("Execute failed!");
            //    result = false;
            //}

            //return result;

     
        public void Rollback()
        {
            try
            {
                if (Success == false & Reversed == true)
                {
                    throw new InvalidOperationException();
                }
                if (Success == true & Reversed == false)
                {
                    //this._account.Balance -= this._amount;

                    _account.Withdraw(this._amount);
                    this._reversed = true;
                }
            }

            catch (InvalidOperationException)
            {
                if (Success == false)
                {
                    Console.WriteLine("You have not yet withdrawn anything");
                }
                else if (Reversed == true)
                {
                    Console.WriteLine("The deposit has already been undone");
                }
            }



            //bool result = this.account.Deposit(this._amount);
            //this._reversed = true;

            //if (result == false)
            //{
            //    Console.WriteLine("can't be reversed.");
            //    this._success = false;
            //}
            //else
            //{
            //    Console.WriteLine("can be reversed");
            //    result = true;
            //}

            //return result;
        }
        public void Print()
        {

            if (Success == true & Reversed == false)
            {
                Console.WriteLine("succeed");
                Console.WriteLine("You have deposited in : " + this._amount);
            }

            else if (Reversed == true)
            {
                Console.WriteLine("reversed succeed, balance remains");
            }
            //try
            //{
            //    Console.WriteLine("Print the current statement? 1 for Yes and 2 for No");
            //    decimal L = Convert.ToDecimal(Console.ReadLine());

            //    if (L == 1)
            //    {
            //        Console.WriteLine("Username : " + abc.Name + "The current balance is " + _amount);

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
