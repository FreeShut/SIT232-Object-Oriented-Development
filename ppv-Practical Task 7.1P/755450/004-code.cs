using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_7._1P
{
    public abstract class Transaction
    {
        public bool _executed;
        public bool _reversed;
        public bool _success;
        protected decimal _amount;
        public DateTime _dateStamp;

        private bool Reversed
        {
            get
            {
                return _reversed;
            }
        }
        private bool Executed
        {
            get
            {
                return _executed;
            }
        }
        public abstract bool Success
        {
            get;
        }

        public DateTime DateStamp
        {
            get
            {
                return _dateStamp;
            }
        }

        public Transaction(decimal amount)
        {
            this._amount = amount;
        }

        public abstract void Print();

        public virtual void Rollback()
        {
           
            if (this._success == true & this.Reversed == false)
            {
                this._reversed = true;
                //this._dateStamp = DateTime.Now;
            }

            if (Success == false & Reversed == true)
            {
                throw new InvalidOperationException();
            }

        }
        public virtual void Execute()
        {
            if (this._amount < 0 | Executed == true)
            {
                //throw new InvalidOperationException();
                throw new Exception("Executed transaction");

            }
            else
            {
                this._executed = true;
                this._success = true;

                //this._dateStamp = DateTime.Now;

            }

        }


    }
}
