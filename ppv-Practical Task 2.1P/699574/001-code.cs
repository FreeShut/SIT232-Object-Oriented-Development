// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;
namespace Sit_232_2._1P
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Mobile jimMobile = new Mobile("Monthly","Samsung Galaxy 56 ", "07712223344",1.1 );

            //Console.WriteLine("Account Type : " + jimMobile.getAccType() + "\nMobile Number : "
            //+ jimMobile.getNumber() + "\nDevice : " + jimMobile.getDevice() + "\nBalance : "
            //+ jimMobile.getBalance());


            //jimMobile.setAccType("PAYG");
            //jimMobile.setDevice("Iphone 11");
            //jimMobile.setNumber("07713334466");
            //jimMobile.setBalance(15.50);

            //Console.WriteLine();
            //Console.WriteLine("Account Type : " + jimMobile.getAccType() + "\nMobile Number : "
            //+ jimMobile.getNumber() + "\nDevice : " + jimMobile.getDevice() + "\nBalance : "
            //+ jimMobile.getBalance());



            //Console.WriteLine();
            //jimMobile.addCredit(10.0);
            //jimMobile.makeCall(5);
            //jimMobile.sendText(2);



            new_user Jackguan = new new_user(0.0);

            Console.WriteLine("\nBalance : " + Jackguan.my_balanc());


            Jackguan.Credit(12);
            Jackguan.sendText(10);
            Jackguan.makeCall(15);
            


            Console.ReadLine();
        }
    }
   
}
