using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_6._2P
{
    internal class Bank
    {
        public Account my_account;
        public List<Account> bank_account = new List<Account>();
        private List<Account> transactions = new List<Account>();


        public Bank(Account account)
        {
            this.my_account = account;
        }
        public  void AddAccount(Account account)
        {
            _ = bank_account.Distinct().ToList();
            bank_account.Add(account);

            if(account.Name == account.Name)
            {
                Console.WriteLine("Current available account are : " + account.Name);
                Console.WriteLine("Account already exists.");
            }
            else
            {
                Console.WriteLine("Current available account are : " + account.Name);
            }
            

          
            //bank_account.Add(account);

           
        }

        public Account GetAccount(string account_name)
        {
            for (int i = 0; i < bank_account.Count; i++)
            {
                if (bank_account[i].Name == account_name)
                {
                    Console.WriteLine(bank_account[i].Name);
                    return bank_account[i];
                }
            }
            return null;
        }
        

        public void ExecuteTransaction(DepositTransaction transaction)
        {
            transaction.Deposit_Execute();
        }
        public void ExecuteTransaction(WithdrowTransaction transaction)
        {
            transaction.WithDraw_Execute();
        }
        public void ExecuteTransaction(TransferTransaction transaction)
        {
            transaction.Transaction_execute();
        }

        
    }
}
