// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;
namespace SIT_232_6._1P
{
    internal class Program
    {
        //static void Main(string[] args)
        //{
            //Q1
            //Bird_class bird1 = new Bird_class();
            //Bird_class bird2 = new Bird_class();

            //Penguin penguin1 = new Penguin();
            //Penguin penguin2 = new Penguin();

            //Duck duck1 = new Duck();
            //Duck duck2 = new Duck();

            //penguin1.name = "Happy Feet";
            //penguin2.name = "Gloria";

            //bird1.name = " Feathers";
            //bird2.name = "Polly";

            //duck1.name = "Daffy";
            //duck1.size = 15;
            //duck1.kind = "Mallard";

            //duck2.name = "Donald";
            //duck2.size = 20;
            //duck2.kind = "Decoy";



            //Console.WriteLine(bird1.ToString());
            //bird1.fly();

            //Console.WriteLine(bird2.ToString());
            //bird2.fly();

            //Console.WriteLine(duck1.ToString());
            //Console.WriteLine(duck2.ToString());

            //Console.WriteLine(penguin1.ToString());
            //penguin1.fly(); 
            //Console.WriteLine(penguin2.ToString());
            //penguin2.fly();

            // Q2
            //List<Bird_class> uh = new List<Bird_class>();


            //Bird_class bird1 = new Bird_class();
            //bird1.name = "Feathers";
            //Bird_class bird2 = new Bird_class();
            //bird2.name = "Polly";

            //Penguin penguin1 = new Penguin();
            //penguin1.name = "Happy Feet";
            //Penguin penguin2 = new Penguin();
            //penguin2.name = "Gloria";

            //Duck duck1 = new Duck();
            //duck1.name = "Daffy";
            //duck1.size = 15;
            //duck1.kind = "Mallard";

            //Duck duck2 = new Duck();
            //duck2.name = "Donald";
            //duck2.size = 20;
            //duck2.kind = "Decoy";


            //uh.Add(bird1);
            //uh.Add(bird2);
            //uh.Add(new Bird_class { name = "Birdy" });
            //uh.Add(duck1);
            //uh.Add(duck2);
            //uh.Add(penguin1);
            //uh.Add(penguin2);

            //foreach (Bird_class bird in uh)
            //{
            //    Console.WriteLine(bird);
            //}

            //Q3
            //Duck duck1 = new Duck();
            //duck1.name = "Daffy";
            //duck1.size = 15;
            //duck1.kind = "Mallard";

            //Duck duck2 = new Duck();
            //duck2.name = "Donald";
            //duck2.size = 20;
            //duck2.kind = "Decoy";

            //List<Duck> ducksToAdd = new List<Duck>()
            //{
            //    duck1,
            //    duck2,
            //};

            //IEnumerable<Bird_class> upcastDucks = ducksToAdd;

            //List<Bird_class>birds = new List<Bird_class>();
            //birds.Add(new Bird_class() { name = "Feather" });

            //birds.AddRange(upcastDucks);

            //foreach(Bird_class bird in birds)
            //{
            //    Console.WriteLine(bird);
            //}
            //Console.ReadLine();


            public class TestAnimal
        {
            public static void Main(String[] args)
            {
                // Using the subclasses
                
                Cat cat1 = new Cat();
                cat1.Greeting();
                Dog dog1 = new Dog();
                dog1.Greeting();
                BigDog bigDog1 = new BigDog();
                bigDog1.Greeting();
                // Using Polymorphism
                Animal animal1 = new Cat();
                animal1.Greeting();
                Animal animal2 = new Dog();
                animal2.Greeting();
                Animal animal3 = new BigDog();
                animal3.Greeting();
                //Animal animal4 = new Animal();
                //animal4.Greeting();
                // Downcast
                Dog dog2 = (Dog)animal2;
                BigDog bigDog2 = (BigDog)animal3;
                Dog dog3 = (Dog)animal3;
                Cat cat2 = (Cat)animal1;//cat cat2 = (Cat)animal2;
                // the animal2 is for the dog gretting,
                // therefore the out put will be incorrect.
                dog2.Greeting(dog2);
                dog3.Greeting(dog3);
                cat2.Greeting();
                bigDog2.Greeting(bigDog2);
                bigDog2.Greeting(bigDog1);
            }
        }

    //}
        
    
    }
    
}
