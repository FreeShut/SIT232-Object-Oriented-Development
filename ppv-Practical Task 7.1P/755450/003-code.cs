// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;
namespace SIT232_7._1P
{
    internal class Banksystem
    {
        public static decimal amount { get; private set; }

        public enum Menuoption
        {
            Withdraw, Deposit, Transfer, AddAccount,FindAccount, History ,Print, Quit
        }

        public static void Addaccount(Bank bank)
        {
            try
            {
                Console.WriteLine("what's the name for your  first new bank account? ");
                string name;

                name = Convert.ToString(Console.ReadLine());

                Console.WriteLine("what's the initial balance of your first new account you want to? ");
                int balance;

                balance = Convert.ToInt32(Console.ReadLine());
                if (balance < 0)
                {
                    throw new FormatException();
                }
                else
                {
                    Account account = new Account(name, balance);

                    bank.AddAccount(account);
                }

                
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.WriteLine("Please type the correct one and try again. Add account failed.");
            }

        }


        public static Account Findaccount(Bank bank)
        {
            string account_name;
            account_name = Convert.ToString(Console.ReadLine());

            return bank.GetAccount(account_name);
        }




        public static void DoWithdraw(Bank bank)
        {
            try
            { 

                Console.WriteLine("Please enter the amount you would like to withdraw: ");
                string answer;

            
                int amount = Convert.ToInt32(Console.ReadLine());
                if (amount < 0)
                {
                    throw new FormatException();
                }
                Console.WriteLine("Please enter the account you would like to withdraw from: ");
                Account account1 = Findaccount(bank);
                WithdrowTransaction withdraw = new WithdrowTransaction(account1, amount);
                bank.ExecuteTransaction(withdraw);
                account1.Withdraw(amount);
                //withdraw.Execute();
                withdraw.Print();

                //if (withdraw.Success == true)
                //{
                //    do
                //    {
                //        Console.WriteLine("Would you like to undo the withdrawl? (Y/N): ");
                //        answer = Console.ReadLine();
                //        if (answer == "Y" | answer == "y")
                //        {
                //            bank.RollbackTransaction(withdraw);
                //            withdraw.Rollback();
                //            withdraw.Print();
                //        }
                //        else if (answer == "N" | answer == "n")
                //        {
                //            return;
                //        }
                //        else
                //        {
                //            Console.WriteLine("Please choose Y/N");
                //        }
                //    }
                //    while (answer != "Y" & answer != "y" & answer != "N" & answer != "n");
                //}

            }
            catch (Exception ex)
            {
                Console.WriteLine("The format of your input is not valid" + ex);
            }

        }
        
        public static void DoDeposit(Bank bank)
        {
            Console.WriteLine("how much would you like to deposit? ");

            string answer;
            try
            {

                int amount = Convert.ToInt32(Console.ReadLine());
                if (amount < 0)
                {
                    throw new FormatException();
                }
                Console.WriteLine("Which account you likt to deposit?");

                Account account1 = Findaccount(bank);
                DepositTransaction deposit = new DepositTransaction(account1, amount);
                bank.ExecuteTransaction(deposit);
                account1.Deposit(amount);
                //deposit.Execute();
                deposit.Print();

                //if (deposit.Success == true)
                //{
                //    do
                //    {

                //        Console.WriteLine("Do you want to redo your steps? Y/N");
                //        answer = Console.ReadLine();


                //        if (answer == "Y")
                //        {
                //            bank.RollbackTransaction(deposit);
                //            deposit.Rollback();
                //            deposit.Print();
                //        }
                //        else if (answer == "N")
                //        {
                //            return;
                //        }
                //        else
                //        {
                //            Console.WriteLine("Error.");
                //        }

                //    }
                //    while (answer != "Y" & answer != "N");

                //}
            }
            catch (FormatException)
            {
                Console.WriteLine("The format of your input is not valid");
            }
        }

        public static void DoPrint(Bank bank)
        {
            try
            {
                Console.WriteLine("Print the current statement? 1 for Yes and 2 for No");
                decimal L = Convert.ToDecimal(Console.ReadLine());
                if (L == 1)
                {
                    Console.WriteLine("Enter the account name you want to print : ");
                    Account account = Findaccount(bank);
                    if(account != null)
                    {
                        account.Print(L);
                    }
                    else
                    {
                        Console.WriteLine("Can't find that account.");
                    }

                    
                }
                else if (L == 2)
                {
                    Console.WriteLine("not print statement.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.WriteLine("Account name does not exists please try again .");
            }

        }
        public static void DoTransfer(Bank bank)
        {
            Console.WriteLine("How much do you want to transfer to your another account?");
            string E;

            try
            {
             int amount = Convert.ToInt32(Console.ReadLine());
                if(amount < 0)
                {
                    throw new FormatException();
                }
                Console.WriteLine("Please enter the account you want to transfer from");
                Account fromAccount = Findaccount(bank);
                Console.WriteLine("Please enter the account you want to transfer to");
                Account toAccount = Findaccount(bank);

                TransferTransaction transfer = new TransferTransaction(fromAccount, toAccount, amount);
                bank.ExecuteTransaction(transfer);
                fromAccount.Withdraw(amount);
                toAccount.Deposit(amount);
                //transfer.Execute();
                transfer.Print();

                //if (transfer.Success == true)
                //{
                //    do
                //    {
                //        Console.WriteLine("Do you want to redo your last steps?  Y/N");
                //        E = Console.ReadLine();
                //        if (E == "Y")
                //        {
                //            bank.RollbackTransaction(transfer);
                //            transfer.Rollback();
                //            transfer.Print();
                //        }
                //        else if (E == "N")
                //        {
                //            return;
                //        }
                //        else
                //        {
                //            Console.WriteLine("Error");
                //        }

                //    }
                //    while (E != "N" & E != "Y");
                //}

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }

        public static void PrintTransactionHistory(Bank bank)
        {
            bank.TransactionHistory();  
        }



        
            public static Menuoption PickOptions()
            {
                Console.WriteLine("Hi, there what can i do for you ? ");
                Console.WriteLine("1. Withdraw, 2. Deposit , 3. Transfer , 4.AddAccount, 5.FindAccount,6. Print History,7.Print , 8. Quit");

                int number = 0;

                number = Convert.ToInt32(Console.ReadLine());

                return (Menuoption)(number - 1);
            }

        
        static void Main(string[] args)
        {
            try
            {
                Menuoption select;

                Console.WriteLine("name of your account: ");
                string name = Convert.ToString(Console.ReadLine());

                Console.WriteLine("Your balance of your account : ");
                decimal money = Convert.ToDecimal(Console.ReadLine());

                Console.WriteLine("Enter your friend's name");
                string name2 = Convert.ToString(Console.ReadLine());

                Console.WriteLine("Enter your friend's balance");
                decimal balance2 = Convert.ToDecimal(Console.ReadLine());


                Account NewAccount1;
                Account NewAccount2;

                NewAccount1 = new Account(name, money);
                NewAccount2 = new Account(name2, balance2);

                Bank bank = new Bank(NewAccount1);

                bank.AddAccount(NewAccount1);
                bank.AddAccount(NewAccount2);





                do
                {
                    select = PickOptions();
                    switch (select)
                    {
                        case Menuoption.Withdraw:
                            {
                                DoWithdraw(bank);
                                break;

                            }
                        case Menuoption.Deposit:
                            {
                                DoDeposit(bank);
                                break;
                            }
                        case Menuoption.Transfer:
                            {
                                DoTransfer(bank);
                                break;

                            }
                        case Menuoption.AddAccount:
                            {
                                Addaccount(bank);
                                break;
                            }
                        case Menuoption.FindAccount:
                            {
                                Console.WriteLine("which account are you looking for ?");
                                Account search = Findaccount(bank);

                                if (search == null)
                                {
                                    Console.WriteLine("can't find in the exixt accounts.");

                                }

                                if (search != null)
                                {
                                    string D;
                                    decimal F;
                                    D = search.Name;
                                    F = search.Balance;

                                    Console.WriteLine("Here is the account you looking for: ");
                                    Console.WriteLine("Name : " + D);
                                    Console.WriteLine("Account balance is : " + Convert.ToString(F));

                                }
                                break;
                            }
                        case Menuoption.History:
                            {
                                PrintTransactionHistory(bank);
                                //bank.TransactionHistory();
                                break;
                            }

                        case Menuoption.Print:
                            {
                                DoPrint(bank);

                                break;
                            }


                        case Menuoption.Quit: Console.WriteLine("end"); break;
                        default: Console.WriteLine("from 1 -> 7 pls : "); break;
                    }
                } while (select != Menuoption.Quit);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            
        }


    }
    
}
