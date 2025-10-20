// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
namespace l
{
    internal class Micorowav
    {
        public static void Main(string[] args)
        {
            int item;
            double time;
            //try
            //{

                Console.WriteLine("Here is the micorowav, how many food you would like to heat it up ? ");
                item = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Cool, so you want to heat up " + item + "items. How long would you like to heat up ? (in mins)");
                time = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Nice, so you want to heat up " + item + "items and with " + time + " mins.");

                if (item == 1 & time > 0)
                {
                    time += 0;
                    Console.WriteLine("Everything is all right.");
                    Console.WriteLine("Heating up " + item + "items and with " + time + " mins.");
                }
                else if (item == 2 & time > 0)
                {
                    time += (time * 0.5);
                    Console.WriteLine("Just reminding you that for 2 items it will take 50% additional heating time from original time you gived me.");
                    Console.ReadLine();

                    Console.WriteLine("Everything is all right.");
                    Console.WriteLine("Heating up " + item + "items and with " + time + " mins.");
                }
                else if (item == 3 & time > 0)
                {
                    time *= 2;
                    Console.WriteLine("Just reminding you that for 2 items it will take double additional heating time from original time you gived me.");
                    Console.ReadLine();

                    Console.WriteLine("Everything is all right.");
                    Console.WriteLine("Heating up " + item + "items and with " + time + " mins.");
                }
                else
                {
                    Console.WriteLine("Error!!!");
                    Console.WriteLine("Please input correct amount and time , that might reached my limit.");
                }
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.ToString());
            //    Console.WriteLine("Please input correct format of amount and time thanks .");
            //}

            //double total;
            //Console.WriteLine("Hi there what can i do for you? ");

            //Console.WriteLine("1-----> heat up");

            //Console.WriteLine("2-----> quick 30s");

            //Console.WriteLine("3-----> unfreeze");

            //Console.WriteLine("4-----> uh, i don't think you will lke this option.....");

            //int Options = Convert.ToInt32(Console.ReadLine());


            //switch (Options)
            //{
            //    case 1:
            //        Console.WriteLine("How many food are you trying to heat up ?");


            //        //Console.WriteLine("btw, for more than one food to heat up, the time will take another 50% of total time . ");
            //        break;

            //    case 2: Console.WriteLine("Coming soon......"); break;

            //    case 3: Console.WriteLine("Coming soon......"); break;

            //    default:

            //        Console.WriteLine("You really pick that option? So sad, there is nothing for you to see. "); break;

            //}


            //int N = Convert.ToInt32(Console.ReadLine());
            ////Console.ReadLine();

            //if (N == 1)
            //{
            //    Console.WriteLine("How long would you like to heat it up ? ");

            //    total = Convert.ToDouble(Console.ReadLine());
            //    if (total <= 5)
            //    {                  Console.WriteLine("So you want to heat up with" + N + " item; and want " + total + "mins to heat that up ? ");

            //        Console.WriteLine("it will take for like " + total + "mins from my recommendation");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Error!");
            //    }


            //}

            //else if (N == 2)
            //{
            //    Console.WriteLine("How long would you like to heat it up ? ");
            //    total = Convert.ToDouble(Console.ReadLine());

            //    if (total > 5 & total <= 10)
            //    {
            //        Console.WriteLine("So you want to heat up with" + N + " item; and want " + total + "mins to heat that up ? ");

            //        total = total * (1 + 0.5);

            //        Console.WriteLine("it will take for like " + total + "mins from my recommendation");

            //    }
            //    else
            //    {
            //        Console.WriteLine("Error!");
            //    }


            //}
            //else if (N == 3)
            //{
            //    Console.WriteLine("How long would you like to heat it up ? ");
            //    total = Convert.ToDouble(Console.ReadLine());

            //    if (total > 10 & total <= 15)
            //    {
            //        Console.WriteLine("So you want to heat up with" + N + " item; and want " + total + "mins to heat that up ? ");
            //        total = total * 2;
            //        Console.WriteLine("it will take for like " + total + "mins , confirm? Y/N");

            //        if (Console.ReadLine() == "Y")
            //        {
            //            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            //            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            //            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            //            Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
            //            Console.WriteLine("DING!!!");
            //        }
            //    }
            //    else
            //    {
            //        Console.WriteLine("Error!");
            //    }

            //}

            //else
            //{
            //    Console.WriteLine("Sorry, that is might reached my limit or please enter a integer . ");
            //}

            //Console.ReadLine();




        }


    }
}
