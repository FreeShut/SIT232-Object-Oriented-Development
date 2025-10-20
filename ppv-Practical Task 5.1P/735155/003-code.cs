// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;
namespace Task02
{
    internal class zoo
    {
        static void Main(string[] args)
        {

            //Animal williamWolf = new Animal("William the Wolf", "Meat", "Dog Village", 50.6, 9, "Grey");
            //Animal tonyTiger = new Animal("Tony the Tiger", "Meat", "Cat land ", 110, 6, "Orange and White");
            //Animal edgarEagle = new Animal("Edgar the Eagle", "Fish", "Bird Mania", 20, 15, "Black");


            Tiger tonytiger = new Tiger("Tony the Tiger", "Meat", "Cat land ", 110, 6, "Orange and White","Siberian","White");
            tonytiger.makeNoise();
            tonytiger.Eat();
            tonytiger.sleep();
            tonytiger.Theoddestage();
            Console.ReadLine();

             

            Feline williamWolf = new Feline("William the Wolf", "Meat", "Dog Village", 50.6, 9, "Grey", "Ethiopia");
            williamWolf.Eat();
            williamWolf.Theoddestage();
            Console.ReadLine();

            eagle edgarEagle = new eagle("Edgar the Eagle", "Fish", "Bird Mania", 20, 15, "Black", "Circaetinae","Black");
            edgarEagle.Eat();
            edgarEagle.Theoddestage();
            Console.ReadLine();

            

            //Feline williamwolf = new Feline("William the Wolf", "Meat", "Dog Village", 50.6, 9, "Grey", "Ethiopia");
            //williamwolf.sleep();
            //Console.ReadLine();

            //Feline tonytiger = new Feline("Tony the Tiger", "Meat", "Cat land ", 110, 6, "Orange and White", "Siberian");
            //tonytiger.sleep();
            //Console.ReadLine();

            //Feline edgarEagle = new Feline("Edgar the Eagle", "Fish", "Bird Mania", 20, 15, "Black", "Circaetinae");
            //edgarEagle.sleep();
            //Console.ReadLine();

            //Feline Tomlion = new Feline("Tom the lion", "Meat", "Lion city", 90, 20, "Orange", "Barbary");
            //Tomlion.Eat();
            //Console.ReadLine();

            //Feline Billpenguin = new Feline("Bill the penguin", "fish", "Ice land", 50, 13, "Bliack and White", "King");
            //Billpenguin.sleep();
            //Billpenguin.Eat();
            //Billpenguin.fat();




        }
    }
}


