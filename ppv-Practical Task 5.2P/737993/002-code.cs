using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_5._2P
{
    internal class TransferTransaction
    {
        private Account _fromAccount;
        private Account _toAccount;
        private decimal _amount;
        private DepositTransaction deposit;
        private WithdrowTransaction withdraw;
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

        public TransferTransaction(Account fromAccount ,Account toAccount, decimal amount)
        {
            this._fromAccount = fromAccount;
            this._toAccount = toAccount;
            this._amount = amount;
            this.withdraw = new WithdrowTransaction(fromAccount, amount);
            this.deposit = new DepositTransaction(toAccount, amount);
        }
       
        
        public void Print()
        {

            if( this.Success == true & this.Reversed == false)
            {
                Console.WriteLine("transfer this amount : " + this._amount + "from " +
                     _fromAccount.Name +"to " + _toAccount.Name);
            }

            else if(this._reversed == true)
            {
                Console.WriteLine("reversed succeed, balance remains same");
            }


            Console.WriteLine("first account name : " + _toAccount.Name);
            Console.WriteLine("current balance : " + _toAccount.Balance);
            Console.WriteLine("second account name : " + _fromAccount.Name);
            Console.WriteLine("current balance : " + _fromAccount.Balance);
     
        }

        public void Transaction_execute()
        {
            try
            {
                if (this._amount > _fromAccount.Balance | this.Executed == true |
                    this._amount < 0)
                {
                    throw new InvalidOperationException();
                }
                    withdraw.Execute();
                    deposit.Execute();
                

                 if (this.withdraw.success == true & this.deposit.Success == true)
                {
                    this._success = true;
                    Console.WriteLine("Transferred" + this._amount + "from" + _fromAccount.Name + "to" + _toAccount.Name);
                }
                 if (this.withdraw.success == false & this.deposit.Success == false)
                {
                    withdraw.Rollback();
                    Console.WriteLine("reversed succeed, balance remain.");
                }
            }
                catch (Exception ex)
                {
                        if(this._amount > _fromAccount.Balance)
                    {
                            Console.WriteLine("you can't do this during transfer.");
                            this._success = false;
                    } 
                        else if(Executed == true)
                    {
                            Console.WriteLine("transfer already done.");
                            this._success = false;
                    }
                        else if(this._amount < 0)
                    {
                            Console.WriteLine("The amount should be positive value.");
                            this._success = false;
                    }
                        Console.WriteLine(ex.ToString());
                }
        }

        public void RollBack()
        {
            try
            {
                if (this.Success == false & this.Reversed == true & this._toAccount.Balance < this._amount)
                {
                    throw new InvalidOperationException();
                }
                if (this.Success == true & this.Reversed == false)
                {
                    //this._fromAccount.Balance += this._amount;
                    //this._toAccount.Balance -= this._amount;

                    this._fromAccount.Deposit(this._amount);
                    this._toAccount.Withdraw(this._amount);

                    this._reversed = true;
                    this._success = false;
                }
            }
            catch (Exception ex)
            {
                if (this.Success == false)
                {
                    Console.WriteLine("transfer succeed.");

                }
                else if(this.Reversed == true)
                {
                    Console.WriteLine("transfer already done.");
                }
                else if(_toAccount.Balance < this._amount)
                {
                    Console.WriteLine("you are not allow to do that.");
                }

                Console.WriteLine(ex.ToString());
            }
            
        }
            

        


    }
}
