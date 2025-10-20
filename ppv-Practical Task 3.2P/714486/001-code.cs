// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

namespace SIT_232_3._2P
{
    internal class Acc  // account
    {
        public enum Menuoption
        {
            Withdraw, Deposit, Print, Quit
        }


        
            public static Menuoption PickOptions()
            {
            try
            {
                Console.WriteLine("Hi, there what can i do for you ? ");
                Console.WriteLine("1. Withdraw, 2. Deposit , 3. Print , 4. Quit");

                int number = 0;

                number = Convert.ToInt32(Console.ReadLine());

                return (Menuoption)(number - 1);
            }
            catch (Exception)
            {
                Console.WriteLine("Error!!");
                return (Menuoption)(4);
                
            }
                
            }
        

        public static void DoWithdraw(Account account)
        {
            Console.WriteLine("how much money you wnna take out? ");
            decimal J = Convert.ToDecimal(Console.ReadLine());
            account.Withdraw(J);

        }

        public static void DoDeposit(Account account)
        {
            Console.WriteLine("how much money you wnna put in? ");
            decimal K = Convert.ToDecimal(Console.ReadLine());
            account.Deposit(K);

        }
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

        static void Main(string[] args)
        {

            Menuoption select;

            Account jack = new Account("Jack ", 100);
            

            do
            {
                select = PickOptions();
                switch (select)
                {
                    case Menuoption.Withdraw:
                    {
                            DoWithdraw(jack); break;
                    }
                    
                    case Menuoption.Deposit:
                        {
                            DoDeposit(jack); break;
                        }
                    case Menuoption.Print:
                        { 
                            DoPrint(jack); break; 
                        }

                    case Menuoption.Quit: Console.WriteLine("end");break;
                        default: Console.WriteLine("from 1 -> 4 pls : ");break;
                }
            } while(select != Menuoption.Quit); 
        }

        
        //public void Total(Account account)
        //{
        //    return account.Total;
        //}
        



        //Jack.Deposit(200);
        //Jack.Withdraw(20);
        //
        //Console.WriteLine("\noriginal balance : " + 100
        //    + "\nAccount name : " + Jack.Name
        //    + "\ncurrent balance : " + Jack.Balance);
        //Jack.Total(0);

        //Console.ReadLine();
    }
    
}
