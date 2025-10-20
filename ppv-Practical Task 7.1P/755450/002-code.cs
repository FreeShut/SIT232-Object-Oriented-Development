using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_7._1P
{

    public class DepositTransaction : Transaction
    {
        private Account _account;
        private bool _success = false;

        public override bool Success
        {
            get { return _success; }
        }

        public DepositTransaction(Account account, decimal amount) : base(amount)
        {
            _account = account;
            _amount = amount;
        }

        public override void Rollback()
        {
            base.Rollback();
            //this._success = _account.Withdraw(_amount);
            //this._account.Balance -= this._amount;
            this._account.Withdraw(this._amount);
        }

        public override void Execute()
        {
            base.Execute();
            //this._success = _account.Deposit(_amount);
            this._account.Deposit(this._amount);
            //this._account.Balance += this._amount;
            this._success = true;
            this._executed = true;
        }

        public override void Print()
        {
            if (Success == true & _reversed == false)
            {
                Console.WriteLine("Succeed");
                Console.WriteLine(_dateStamp);
            }
            if (_reversed == true)
            {
                Console.WriteLine("Reversed succeed");
                Console.WriteLine(_dateStamp);
            }
            
        }
    }
   
}
