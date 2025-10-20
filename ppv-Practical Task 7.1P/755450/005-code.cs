//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_7._1P
{
    public class TransferTransaction : Transaction
    {
        private Account _toAccount;
        private Account _fromAccount;
        private DepositTransaction _theDeposit;
        private WithdrowTransaction _theWithdraw;



        public TransferTransaction(Account toAccount, Account fromAccount, decimal amount) : base(amount)
        {
            WithdrowTransaction Withdraw = new WithdrowTransaction(fromAccount, amount);
            _theWithdraw = Withdraw;
            _fromAccount = fromAccount;

            DepositTransaction Deposit = new DepositTransaction(fromAccount, amount);
            _theDeposit = Deposit;
            _toAccount = toAccount;

            _amount = amount;

        }

        public override bool Success
        {
            get { return _theWithdraw.Success && _theDeposit.Success; }
        }

        public override void Rollback()
        {
            base.Rollback();
            if (_theWithdraw.Success == true)
            {
                _theWithdraw.Rollback();
            }

            if (_theDeposit.Success == true)
            {
                _theDeposit.Rollback();
            }
        }

        public override void Execute()
        {
            base.Execute();

            _theWithdraw.Execute();
            if (_theWithdraw._success == true)
            {
                _theDeposit.Execute();
                if (_theDeposit._success == false)
                {
                    Console.WriteLine("something not right");
                    _theWithdraw.Rollback();
                }
                else
                {
                    Console.WriteLine("alg");
                }
            }
            
        }
        public override void Print()
        {
           

            if (Success == true & _reversed == false)
            {
                Console.WriteLine("transfer this amount : " + this._amount + "from " +
                     _fromAccount.Name + "to " + _toAccount.Name);
            }

            else if (_reversed == true)
            {
                Console.WriteLine("reversed succeed, balance remains same");
            }


            Console.WriteLine("first account name : " + _toAccount.Name);
            Console.WriteLine("current balance : " + _toAccount.Balance);
            Console.WriteLine("second account name : " + _fromAccount.Name);
            Console.WriteLine("current balance : " + _fromAccount.Balance);
        }
        //public override void Print()
        //{
        //    if (Success == true & _reversed == false)
        //    {
        //        Console.WriteLine("Succeed");
        //        Console.WriteLine(DateStamp);
        //    }
        //    if (_reversed == true)
        //    {
        //        Console.WriteLine("Reversed succeed");
        //        Console.WriteLine(DateStamp);
        //    }
        //if (Success == false)
        //{
        //    Console.WriteLine("Error!");
        //    Console.WriteLine(DateStamp);
        //}
    }
}
    //internal class TransferTransaction
    //{
    //    private Account _fromAccount;
    //    private Account _toAccount;
    //    private decimal _amount;
    //    private DepositTransaction deposit;
    //    private WithdrowTransaction withdraw;
    //    private bool _executed = false;
    //    private bool _success = false;
    //    private bool _reversed = false;


    //    public bool Executed
    //    {
    //        get { return _executed; }
    //    }
    //    public bool Success
    //    {
    //        get { return _success; }
    //    }
    //    public bool Reversed
    //    {
    //        get { return _reversed; }
    //    }

    //    public TransferTransaction(Account fromAccount, Account toAccount, decimal amount)
    //    {
    //        this._fromAccount = fromAccount;
    //        this._toAccount = toAccount;
    //        this._amount = amount;
    //        this.withdraw = new WithdrowTransaction(fromAccount, amount);
    //        this.deposit = new DepositTransaction(toAccount, amount);
    //    }


    //    public void Print()
    //    {

    //        if (Success == true & Reversed == false)
    //        {
    //            Console.WriteLine("transfer this amount : " + this._amount + "from " +
    //                 _fromAccount.Name + "to " + _toAccount.Name);
    //        }

    //        else if (this._reversed == true)
    //        {
    //            Console.WriteLine("reversed succeed, balance remains same");
    //        }


    //        Console.WriteLine("first account name : " + _toAccount.Name);
    //        Console.WriteLine("current balance : " + _toAccount.Balance);
    //        Console.WriteLine("second account name : " + _fromAccount.Name);
    //        Console.WriteLine("current balance : " + _fromAccount.Balance);
    //    }

    //    public void Execute()
    //    {
    //        try
    //        {
    //            if (this._amount > _fromAccount.Balance & Executed == true & this._amount < 0)
    //            {
    //                throw new Exception();
    //            }
    //            withdraw.Execute();
    //            deposit.Execute();

    //            if (withdraw.success == true & deposit.Success == true)
    //            {
    //                this._success = true;
    //                Console.WriteLine("succeed");
    //            }
    //            if (withdraw.success == true & deposit.Success == false)
    //            {
    //                withdraw.Rollback();
    //                Console.WriteLine("reversed succeed, balance remain.");
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            if (this._amount > _fromAccount.Balance)
    //            {
    //                Console.WriteLine("you can't do this during transfer.");
    //                this._success = false;
    //            }
    //            else if (Executed == true)
    //            {
    //                Console.WriteLine("transfer already done.");
    //                this._success = false;
    //            }
    //            else if (this._amount < 0)
    //            {
    //                Console.WriteLine("The amount should be positive value.");
    //                this._success = false;
    //            }
    //            Console.WriteLine(ex.ToString());
    //        }
    //    }

    //    public void RollBack()
    //    {
    //        try
    //        {
    //            if (Success == false & Reversed == true & this._toAccount.Balance < this._amount)
    //            {
    //                throw new InvalidOperationException();
    //            }
    //            if (Success == true & this.Reversed == false)
    //            {
    //                this._fromAccount.Balance += this._amount;
    //                this._toAccount.Balance -= this._amount;
    //                this._reversed = true;
    //                this._success = false;
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            if (Success == false)
    //            {
    //                Console.WriteLine("transfer succeed.");

    //            }
    //            else if (Reversed == true)
    //            {
    //                Console.WriteLine("transfer already done.");
    //            }
    //            else if (_toAccount.Balance < _amount)
    //            {
    //                Console.WriteLine("you are not allow to do that.");
    //            }

    //            Console.WriteLine(ex.ToString());
    //        }

    //    }

    //}


//namespace SIT232_7._1P
//{
//    public class TransferTransaction : Transaction
//    {
//        private Account _toAccount;
//        private Account _fromAccount;
//        private DepositTransaction _theDeposit;
//        private WithdrowTransaction _theWithdraw;



//        public TransferTransaction(Account toAccount, Account fromAccount, decimal amount) : base(amount)
//        {
//            WithdrowTransaction Withdraw = new WithdrowTransaction(fromAccount, amount);
//            _theWithdraw = Withdraw;
//            _fromAccount = fromAccount;

//            DepositTransaction Deposit = new DepositTransaction(fromAccount, amount);
//            _theDeposit = Deposit;
//            _toAccount = toAccount;

//            _amount = amount;

//        }

//        public override bool Success
//        {
//            get { return this._theWithdraw.Success && this._theDeposit.Success; }
//        }

//        public override void Rollback()
//        {
//            base.Rollback();
//            if (this._theWithdraw.Success == true)
//            {
//                this._theWithdraw.Rollback();
//            }

//            if (this._theDeposit.Success == true)
//            {
//                this._theDeposit.Rollback();
//            }
//        }

//        public override void Execute()
//        {
//            base.Execute();

//            this._theDeposit.Execute();
//            this._theDeposit.Execute();
//            //if (this._theWithdraw.Success == true)
//            //{
//            //    this._theDeposit.Execute();
//            //    if (this._theDeposit.Success == false)
//            //    {
//            //        this._theWithdraw.Rollback();
//            //    }
//            //}
//        }
//        public override void Print()
//        {
//            if (this.Success == true & this._reversed == false)
//            {
//                Console.WriteLine("Succeed");
//                Console.WriteLine("transfer this amount : " + this._amount + "from " +
//                     _fromAccount.Name + "to " + _toAccount.Name);
//                Console.WriteLine("Time : " + DateTime.Now);
//            }
//            if (this._reversed == true)
//            {
//                Console.WriteLine("Reversed succeed");
//                Console.WriteLine("Time : " + DateTime.Now);
//            }
//            else
//            {
//                Console.WriteLine("Error!!!");
//                this._reversed = true;
//                Console.WriteLine("Reversed succeed");
//                Console.WriteLine("Time : " + DateTime.Now);

//            }

//        }
//    }

//}
