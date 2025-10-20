// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;

namespace SIT_232_2._3C
{
    internal class Program
    {

        static void Main(string [] args)
        {


            //DateTime haha = DateTime.Now;

            //Console.WriteLine(haha.ToString());


            //DateTime now = DateTime.Now;

            //Console.WriteLine(now.ToString("F"));

            MyTime Jack = new MyTime(54, 52, 24);
            Jack.SetHour(54);
            Jack.SetMinute(52);
            Jack.SetSecond(24);

            Console.WriteLine("the current time is : "+Jack.GetHour() + ":" + Jack.GetMinute() + ":" + Jack.GetSecond());

            
            //Console.WriteLine("after we change time like 40hours and 60minutes and 70 seconds");
            //Jack.SetHour(40);
            //Jack.SetMinute(60);
            //Jack.SetSecond(70);
            //Console.WriteLine("the current time is : " + Jack.GetHour() + ":" + Jack.GetMinute() + ":" + Jack.GetSecond());

            Jack.Mytime_Next_Hour();
            Jack.Mytime_Next_Minutes();
            Jack.Mytime_Next_Second();

            Console.WriteLine("the next time is : " + Jack.GetHour() + ":" + Jack.GetMinute() + ":" + Jack.GetSecond());

            Jack.PreviousHour();
            Jack.PreviousMinute();  
            Jack.PreviousSecond();

            Console.WriteLine("the previous time is : " + Jack.GetHour() + ":" + Jack.GetMinute() + ":" + Jack.GetSecond());

        }
    }
}

