// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;
namespace SIT232_5._1P
{
    internal class Zoo_Park
    {
        static void Main(string[] args)
        {
            //int A;
            //int B;
            Animal williamWolf = new Animal("William the Wolf", "Meat", "Dog Village", 50.6, 9, "Grey");
            williamWolf.eatMeat();
            williamWolf.Eat();
            williamWolf.makeNoise();
            williamWolf.makeWolfNoise();
            williamWolf.sleep();
            Console.ReadLine();
            //Console.WriteLine("do you want to fed william the wolf some Meat? 1 for Yes and 2 for no ");
            //A = Convert.ToInt32(Console.ReadLine());


            //if (A == 1)
            //{
            //    Console.WriteLine("Good you fed one Meat to the William wolf.");
            //    williamWolf.Eat();
            //}
            //else if (A == 2)
            //{
            //    Console.WriteLine("You chose not to fed him.");
            //}
            //else
            //{
            //    Console.WriteLine("Error, enter value number pls. ");
            //}
            //Console.WriteLine("Do you want to let him back to sleep? 1 for yes and 2 for no.");
            //B = Convert.ToInt32(Console.ReadLine());
            //if (B == 1)
            //{
            //    Console.WriteLine("Good, William wolf is back to sleep.");
            //    williamWolf.sleep();
            //}
            //else if (B == 2)
            //{
            //    Console.WriteLine("You chose not to let him sleep");
            //}
            //else
            //{
            //    Console.WriteLine("Error!!!");

            //}

            Animal tonyTiger = new Animal("Tony the Tiger", "Meat", "Cat land ", 110, 6, "Orange and White");
            tonyTiger.eatMeat();
            tonyTiger.Eat();
            tonyTiger.makeNoise();
            tonyTiger.makeLionNoise();
            tonyTiger.sleep();
            Console.ReadLine();
            
            
            
            Animal edgarEagle = new Animal("Edgar the Eagle", "Fish", "Bird Mania", 20, 15, "Black");
            edgarEagle.eatBerries();
            edgarEagle.Eat();
            edgarEagle.makeNoise();
            edgarEagle.makeEagleNoise();
            edgarEagle.sleep();
            Console.ReadLine();

        }
    }
}


