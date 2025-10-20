// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");
using System;
namespace SIT232_5._1P_Q6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClassA a = new ClassA();
            ClassB b = new ClassB();
            Console.WriteLine("Sum by class A: {0}", a.Sum(3));
            Console.WriteLine("Product by class A: {0}", a.Product(3));
            Console.WriteLine("Division by class A: {0}", a.Diveision(3));
            Console.WriteLine("Sum by class B: {0}", b.Sum(3));
            Console.WriteLine("Product by class B: {0}", b.Product(3));
            Console.WriteLine("Division by class B: {0}", b.Diveision(3));
            b.PrintResults(3);
        }
    }
}









//Does b, the instance of ClassB, have an instance variable i accessible?
//A: no it donesn't. Because that's the privatve value, you either definde the value of it or make it public.

//Is the first call to Console.WriteLine in PrintResults in ClassB legal?
//A: no it's not, because the value of i hasn't be define, "Console.WriteLine("i : {0}",i);".  

//Is the second call to Console.WriteLine in PrintResults in ClassB legal?
//A: Console.WriteLine("Sum(j): {0}", Sum(j)); yes it is legal, Because class B has conmbin with class A already, therefore some of the function in Class a
//Class B also can use it.
