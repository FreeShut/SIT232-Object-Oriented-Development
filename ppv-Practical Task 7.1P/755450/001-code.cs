using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_7._1P
{
    internal class Bank
    {
        public Account my_account;
        public List<Account> bank_account = new List<Account>();    
        private List<Transaction> transactions = new List<Transaction>();


        public string Name
        {
            get { return Name; }
            set { this.Name = value; }
        }
        public Bank(Account account)
        {
            this.my_account = account;
            
            this.my_account.Balance = account.Balance;
        }
       
        public void AddAccount(Account account)
        {
            _ = bank_account.Distinct().ToList();
            bank_account.Add(account);

            if (account.Name == account.Name)
            {
                Console.WriteLine("Current available account are : " + account.Name);
            }
            else
            {
                Console.WriteLine("Account already exists.");
            }
        }

        public Account GetAccount(string account_name)
        {
            for(int i = 0; i < bank_account.Count; i++)
            {
                if(bank_account[i].Name == account_name)
                {
                    return bank_account[i];
                }
            }
            return null;

            
        }

        public void TransactionHistory()
        {
                for (int i = 0; i < transactions.Count; i++)
                {

                    Console.WriteLine("Transaction number: " + i);
                    Console.WriteLine("Type: " + transactions[i]);
                    Console.WriteLine("User name : " + bank_account[i].Name);
                    Console.WriteLine("Blance remain : " + bank_account[i].Balance);
                    Console.WriteLine("Time : " + DateTime.Now);
                    Console.WriteLine();
                    //transactions[i].Print();


                }

                Console.WriteLine("Do you want to Rollback some of the transactions? Y/N?");
                string answers;
                answers = Console.ReadLine();
                if (answers == "Y")
                {
                    Console.WriteLine("Sure, which one do you want to roll back?");
                    int a = Convert.ToInt32(Console.ReadLine());


                    if (a < 0)
                    {
                        Console.WriteLine("Error!!");
                    }
                    else if (a >= 0)
                    {
                        transactions[a].Rollback();

                        Console.WriteLine("Succeed.");
                    }
                    else
                    {
                        Console.WriteLine("wrong number");
                    }


                }
                else
                {
                    Console.WriteLine("alg");
                    Console.ReadLine();
                }
            
            
            
            //foreach(Transaction transaction in transactions)
            //{
            //    transaction.Print();
            //}
            



        }


        public void ExecuteTransaction(Transaction transaction)
        {
            transactions.Add(transaction);
            //transaction.Execute();
        }
        public void RollbackTransaction(Transaction transaction)
        {
            if(transactions.Count > 0)
            {
                foreach(Transaction t in transactions)
                    t.Rollback();
            }
        }
        //public void ExecuteTransaction(DepositTransaction transaction)
        //{
        //    transaction._dateStamp = DateTime.Now;

        //}
        //public void ExecuteTransaction(WithdrowTransaction transaction)
        //{
        //    transaction._dateStamp = transaction.DateStamp;
        //}
        //public void ExecuteTransaction(TransferTransaction transaction)
        //{
        //    transaction.Execute();

        //}


    }
}
