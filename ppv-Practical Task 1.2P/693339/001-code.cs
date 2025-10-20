using System;
namespace Guess
{
    internal class A
    {
        static void Main(string[] args)
        {
            int number;
            int guess = 0;
            //int min = 0;
            //int max = 10;
            //Random random = new Random();
            //number = random.Next(min, max + 1);
            while (guess < 1)
            {
                try
                {

                    do
                    {

                        Console.WriteLine("User one enter a number : " + "(between 1 and 10 pls .)");

                        number = Convert.ToInt32(Console.ReadLine());

                        do
                        {
                            Console.WriteLine("guess a number between 1 and 10 from user 1. ");
                            guess = Convert.ToInt32(Console.ReadLine());

                            Console.WriteLine("your guess is : " + guess);

                            if (guess > number)
                            {
                                Console.WriteLine("your answer is way too large !!");
                            }
                            else if (guess < number)
                            {
                                Console.WriteLine("your answer is way too small !!");
                            }
                            else if (guess == number)
                            {
                                Console.WriteLine("Nice, you got it right!!");
                                Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~");
                                Console.WriteLine("==========================");

                                Console.WriteLine("one more time ?  Y/N ");
                                if (Console.ReadLine() == "Y")
                                {
                                    Console.WriteLine("One sec pls. ");
                                }
                                else
                                {
                                    Console.WriteLine("thanks for playing . ");
                                }
                            }
                        } while (guess != number);



                    } while (guess == number);
                }
                catch (Exception e)
                {
                    Console.Write(e.ToString());
                    Console.WriteLine("Please enter with correct format.");
                }
            }















        }
    }
}
