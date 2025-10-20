using System;
namespace SIT232_5._2P
{
    internal class Bank_system
    {
        //public static decimal amount { get; private set; }

        public enum Menuoption
        {
            Withdraw, Deposit, Transfer ,Print, Quit
        }
        
        public static void DoWithdraw(Account account)
        {
            Console.WriteLine("How much would you like to take out?");
            string answer;

            try
            {
                
                int amount = Convert.ToInt32(Console.ReadLine());
                if(amount < 0)
                {
                    throw new FormatException();
                }

                WithdrowTransaction withdrow = new WithdrowTransaction(account, amount);
                
                withdrow.Execute();
                withdrow.Print();


                if(withdrow.success == true)
                {
                    do
                    {
                        Console.WriteLine("Do you want to redo your steps? Y/N");
                        answer = Console.ReadLine();
                        if (answer == "Y")
                        {
                            withdrow.Rollback();
                            withdrow.Print();
                        }
                        else if(answer == "N")
                        {
                            return;
                        }
                        else
                        {
                            Console.WriteLine("Error");
                        }

                    }
                    while (answer != "Y" & answer != "N");
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            
            //try
            //{
            //    Console.WriteLine("How much money you want take out?");
            //    decimal A = Convert.ToDecimal(Console.ReadLine());
            //    if (A < account.Balance)
            //    {
            //        //A = account.amount - A; 
            //    }
            //    WithdrowTransaction withdrow = new WithdrowTransaction(account,amount);
            //    withdrow.Execute();

            //    withdrow.
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.ToString());
            //}
        }
        //public  void execute(WithdrowTransaction account)
        //{
        //    try
        //    {
        //        if ( this._executed == false)
        //        {
        //            throw new InvalidOperationException();
        //        }
        //        else
        //        {
        //            account.Execute();
        //            Console.WriteLine("alg");
        //        }
        //    }
        //    catch (InvalidOperationException ex)
        //    {
        //        Console.WriteLine(ex.Message);
        //    }

        //}
        //public void rollback(WithdrowTransaction account)
        //{
        //    if(this._executed == true)
        //    {
        //        account.Rollback();
           
        //    }
        //    else
        //    {
        //        throw new InvalidOperationException ();
        //    }
        //}
        public static void DoDeposit(Account account)
        {
            Console.WriteLine("how mouch would you like to deposit? ");
            string B;
            try
            {
                int amount = Convert.ToInt32(Console.ReadLine());
                DepositTransaction deposit = new DepositTransaction(account,amount);
                
                deposit.Execute();
                deposit.Print();

                if(deposit.Success == true)
                {
                    do
                    {
                        
                        Console.WriteLine("Do you want to redo your steps? Y/N");
                        B = Console.ReadLine();


                        if (B == "Y")
                        {
                            deposit.Rollback();
                            deposit.Print();
                        }
                        else if(B == "N")
                        {
                            return;
                        }
                        else
                        {
                            Console.WriteLine("Error.");
                        }
                        
                    }
                    while (B != "Y" & B != "N" );

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
        //{
        //    try
        //    {
        //        Console.WriteLine("How much money you want to save in to ? ");
        //        decimal B = Convert.ToDecimal(Console.ReadLine());

        //        if (B < 0)
        //        {
        //            Console.WriteLine("Error, not allowed");
        //            //this._executed = false;
        //            //this._success = false;
        //        }
        //        else if (B > 0)
        //        {
        //            account.Deposit(B);
        //            //this._executed = true;
        //            //this._success = true;
        //        }
        //        else
        //        {
        //            Console.WriteLine("please enter something valued");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine(ex.ToString());
        //    }
        //}
        public static void DoPrint(Account account)
        {
            Console.WriteLine("Print the current statement? 1 for Yes and 2 for No");
            decimal L = Convert.ToDecimal(Console.ReadLine());
            if (L == 1)
            {
               account.Print(L);
            }
            else if (L == 2)
            {
                Console.WriteLine("not print statement.");
            }
        }





        //    Account criedit = new Account("crid", 200);
        //    Account saving = new Account("saving", 100);

        //    WithdrowTransaction Jack = new WithdrowTransaction(criedit, 100);
        //    DepositTransaction Mark = new DepositTransaction(saving, 200);
        //    TransferTransaction account = new TransferTransaction(criedit,saving, 50);

        //    Console.ReadLine();


        //    Mark.Print();


        //    Console.ReadLine();

        //    account.Withdraw(10);
        //    account.Deposit(10);
        //    account.Print();



        public static void DoTransfer(Account fromAccount, Account toAccount)
        {
            Console.WriteLine("How much do you want to transfer to your another account?");
            string answer;

            try
            {
                int amount = Convert.ToInt32(Console.ReadLine());
                

                TransferTransaction transfer = new TransferTransaction(fromAccount, toAccount, amount);
                transfer.Transaction_execute();
                transfer.Print();

                if(transfer.Success == true)
                {
                    do
                    {
                        Console.WriteLine("Do you want to redo your last steps?  Y/N");
                        answer = Console.ReadLine();
                        if(answer == "Y")
                        {
                            transfer.RollBack();
                            transfer.Print();
                        }
                        else if(answer == "N")
                        {
                            return ;
                        }
                        else
                        {
                            Console.WriteLine("Error");
                        }

                    }
                    while(answer != "N" & answer != "Y");
                }
                
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString()) ;
            }
        }





       
            public static Menuoption PickOptions()
            {
                Console.WriteLine("Hi, there what can i do for you ? ");
                Console.WriteLine("1. Withdraw, 2. Deposit , 3. Transfer , 4. Print , 5. Quit" );

                int number = 0;

                number = Convert.ToInt32(Console.ReadLine());

                return (Menuoption)(number - 1);
            }

        
        static void Main(string [] args)
        {
            Menuoption select;

            Account Jack = new Account("Jack ", 100);
            Account Bill = new Account("Bill", 200);



            do
            {
                select = PickOptions();
                switch (select)
                {
                    case Menuoption.Withdraw:
                        {
                            DoWithdraw(Jack);
                            break;

                        }
                    case Menuoption.Deposit:
                        {
                            DoDeposit(Bill);
                            break;
                        }
                    case Menuoption.Transfer:
                        {
                            DoTransfer(Jack,Bill);
                            break;

                        }
                    case Menuoption.Print:
                        {
                            Console.WriteLine("First account : ");
                            DoPrint(Jack);
                            Console.WriteLine("Second account : ");
                            DoPrint(Bill);
                            break;
                        }

                    case Menuoption.Quit: Console.WriteLine("end"); break;
                    default: Console.WriteLine("from 1 -> 4 pls : "); break;
                }
            } while (select != Menuoption.Quit);
        }
    }
}