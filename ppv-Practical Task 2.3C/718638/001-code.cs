using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT_232_2._3C
{
    internal class MyTime
    {
        private int hour = 0;
                int minute = 0 ;
                int second = 0;





        public MyTime(int hour, int minute, int second)
        {
            this.hour = hour;
            this.minute = minute;
            this.second = second;
            
        }

        

        public void SetTime(int new_hour,int new_minute, int new_second)
        {
           hour = new_hour;
           minute = new_minute;
           second = new_second;

        }
        public void SetHour(int hour)
        {
            if (hour >= 24)
            {
                this.hour = hour - 24;
                
                if(this.hour > 24)
                {
                    this.hour -= 24;
                    Console.WriteLine("the current hour is : " + GetHour());
                }
            }
            else
            {
                Console.WriteLine("the current hour is : " + GetHour());
            }
              
        }

        public void SetMinute(int minute)
        {
            if(minute >= 60)
                this.minute = minute - 60;
            this.hour = hour + (minute / 60);
            Console.WriteLine("the current minute is : " + GetMinute());
        }

        public void SetSecond(int second)
        {
            if(second >= 60)
                this.second = second - 60;
            this.minute = minute + (second / 60);
            Console.WriteLine("the current second is : " + GetSecond());
            
        }

        public int GetHour()
        {
            return hour;
        }
        public int GetMinute()
        {
            return minute;
        }
        public int GetSecond()
        {
            return second;
        }

        public void Mytime_Next_Hour()
        {
            
            if (hour > 24)
            {
                this.hour = hour - 24;
                hour++;
                Console.WriteLine("the next hour is : " + GetHour());
            }
            else if(hour < 24)
            {
                hour++;
                Console.WriteLine("the next hour is : " + GetHour());
            }
            else
            {
                this.hour = 0;
                hour++;
                Console.WriteLine("the next hour is : " + GetHour());
            }
            
        }
        public void Mytime_Next_Minutes()
        {

            if (minute > 60)
            {
                this.minute = minute - 60;
                this.hour = hour + (minute / 60);
                minute++;
                Console.WriteLine("the next minute is : " + GetMinute());
            }
            else if (minute == 60 & second == 60)
            {

                this.minute = 1;
                Console.WriteLine("the next minute is : " + GetMinute());
            }
            else if(minute == 60)
            {
                this.minute = 0;
                Console.WriteLine("the next minute is : " + GetMinute());
            }
        
            else
            {
                minute++;
                Console.WriteLine("the next minute is : " + GetMinute());
            }
        
            
        }
        public void Mytime_Next_Second()
        {
            
            if (second > 60)
            {
                this.second = second - 60;
                this.minute = minute + (second / 60);
                Console.WriteLine("the next second is : " + GetSecond());
            }
            else if(second == 60)
            {
                this.second = 0;
                Console.WriteLine("the next second is : " + GetSecond());
            }
            else
            {
                second++;
                Console.WriteLine("the next second is : " + GetSecond());
            }
            
        }

        public void PreviousSecond()
        {
            if(second < 60)
            {
                second--;
                Console.WriteLine("the previous  second is : " + GetSecond());
            }
            else if (second == 0)
            {
                this.second = 59;
                Console.WriteLine("the next second is : " + GetSecond());
            }
            else 
            {
                second++;
            }
        }

        public void PreviousMinute()
        {
            if (minute < 59 & minute == 0)
            {
                this.minute = 59;
                Console.WriteLine("the previous minute is : " + GetMinute());
            }
            else if (minute == 0)
            {
                this.minute = 59;
                Console.WriteLine("the previous minute is : " + GetMinute());
            }
            else {minute--;}
        }

        public void PreviousHour()
        {
            if(hour < 24)
            {
                hour--;
                Console.WriteLine("the previous hour is : " + GetHour());
            }
            if (hour == 0)
            {
                this.hour = 23;
                Console.WriteLine("the previous hour is : " + GetHour());
            }
        }

       

        

        
    }

    
}
