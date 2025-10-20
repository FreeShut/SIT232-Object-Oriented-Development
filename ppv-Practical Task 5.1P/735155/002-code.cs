using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task02
{
    internal class Animal
    {
        private string name;
        private int age;
        private string diet;
        private string location;
        private double weight;
        private string colour;



        public Animal(string name, string diet, string location, double weight, int age, string colour)
        {
            this.name = name;
            this.diet = diet;
            this.location = location;
            this.weight = weight;
            this.age = age;
            this.colour = colour;
        }
        public virtual void Eat()
        {
            string A;
            A = this.name;
            if (A == "Tony the Tiger")
            {
                Console.WriteLine(A + " is love to eat " + this.diet);
                Console.WriteLine(A + " can eat 20lbs of meat");
            }
            else if (A == "William the Wolf")
            {
                Console.WriteLine(A + " is love to eat " + this.diet);
                Console.WriteLine(A + " can eat 10lbs of meat");
            }
            else if (A == "Edgar the Eagle")
            {
                Console.WriteLine(A + " is love to eat " + this.diet);
                Console.WriteLine(A + " can eat 1lb of fish ");
            }
            else if (A == "Tom the lion")
            {
                Console.WriteLine(A + "is love to eat " + this.diet);
                Console.WriteLine(A + " can eat 25lbs of meat");
            }
            else if (A == "Bill the penguin")
            {
                Console.WriteLine(A + "is love to eat " + this.diet);
                Console.WriteLine(A + " can eat 18b of fish");
            }

        }
        public virtual void sleep()
        {
            string B;
            B = this.name;
            Console.WriteLine(B + " is back to " + this.location + "to sleep");
        }
        public virtual void makeNoise()
        {
            string C;
            C = this.name;
            Console.WriteLine(C + " he is making noise at " + this.location);
        }
        public void layEgg()
        {
            string D;
            D = this.name;
            Console.WriteLine(D + " he is going to lay down an egg at " + this.location);
        }
        public void fly()
        {
            string F;
            F = this.name;
            Console.WriteLine(F + " he is going to fly to the sky, from " + this.location);
        }

        public virtual void fat()
        {
            string G;
            G = this.name;
            Console.WriteLine(G + " Do you know that each King Penguin has  up to 30% of its body weight as blubber (fat). ");
        }
        public virtual void Theoddestage()
        {
            string G;
            G = this.name;
            if (G == "Tony the Tiger")
            {
                Console.WriteLine(G + " is  " + this.age + "-year-old");
                Console.WriteLine(G + " But he is not oddest here. He is youngest one.");
            }
            else if (G == "William the Wolf")
            {
                Console.WriteLine(G + " is  " + this.age + "-year-old");
                Console.WriteLine(G + " But he is not oddes here.");
            }
            else if (G == "Edgar the Eagle")
            {
                Console.WriteLine(G + " is : " + this.age + "-year-old");
                Console.WriteLine(G + " he is the oddest one here. ");
            }
        }
    }
    class Tiger : Animal
    {

        private string species;
        private string colourstripes;

        public Tiger(string name, string diet, string location, double weight, int age, string colour, string species, string colourstripes)
            : base(name, diet, location, weight, age, colour)
        {
            this.species = species;
            this.colourstripes = colourstripes;
        }
        //private string _name;
        //private int _age;
        //private string _diet;
        //private string _location;
        //private double _weight;
        //private string _colour;



        //public Tiger(string _name, string _diet, string _location, double _weight, int _age, string _colour)
        //{
        //    this._name = _name;
        //    this._diet = _diet;
        //    this._location = _location;
        //    this._weight = _weight;
        //    this._colour = _colour;
        //    this._age = _age;
        //}
        //public override void makeNoise()
        //{
        //    base.makeNoise();
        //    Console.WriteLine(": ROAARRRR");    
        //}
        //public override void Eat()
        //{
        //    base.Eat();
        //}
        //public override void sleep()
        //{
        //    base.sleep();
        //}

    }


    class Feline : Animal
    {
        private string species;

        public Feline(string name, string diet, string location, double weight, int age, string colour, string species)
            : base(name, diet, location, weight, age, colour)
        {
            this.species = species;

        }

        public override void sleep()
        {
            base.sleep();
        }

        public override void Eat()
        {
            base.Eat();
        }
        public override void makeNoise()
        {
            base.makeNoise();
        }
        public override void fat()
        {
            base.fat();
        }

    }

    //class Tiger : Feline
    //{
    //private string colourstripes;
    //    public Tiger(string name, string diet, string location, double weight, int age, string colour, string species, string colourstripes)
    //        : base(name, diet, location, weight, age, colour,species)
    //    {
    //        this.colourstripes = colourstripes;

    //    }
    //}

    class eagle : Animal
    {

        private string species;
        private string colourstripes;

        public eagle(string name, string diet, string location, double weight, int age, string colour, string species, string colourstripes)
            : base(name, diet, location, weight, age, colour)
        {
            this.species = species;
            this.colourstripes = colourstripes;
        }
    }
}

