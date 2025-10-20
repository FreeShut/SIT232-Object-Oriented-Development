using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SIT232_5._1P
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
        public void Eat()
        {
            string A;
            A = this.name;
            Console.WriteLine( A + " is love to eat " + this.diet);
        }
        public void sleep()
        {
            string B;
            B = this.name;
            Console.WriteLine(B + " is back to " + this.location + "to sleep");
        }
        public void makeNoise()
        {
            string C;
            C = this.name;
            Console.WriteLine(C + " he is making noise at " + this.location);
        }

        public void makeLionNoise()
        {
            string D;
            D = this.name;
            Console.WriteLine(D + ": Roar~~~ Roar~~~~");
        }
        public void makeEagleNoise()
        {
            string E;
            E = this.name;
            Console.WriteLine(E + " : Cry~~~~ Cry~~~~~");

        }
        public void makeWolfNoise()
        {
            string W;
            W = this.name;
            Console.WriteLine(W + " : Howl~~~~~  Howl~~~~~" );
        }
        public void eatMeat()
        {
            string F;
            F = this.name;
            Console.WriteLine(F + " this animal only eat meat.");
        }
        public void eatBerries()
        {
            string G;
            G = this.name;
            Console.WriteLine(G + "this animal only eat berries.");
        }

    }
    
  
}
