// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;
namespace ABC
{
    class A
    {

        //Q1 NullReferenceException
        public static void Main()
        {
            try
            {

                int[] values = null;
                for (int ctr = 0; ctr <= 9; ctr++)
                    values[ctr] = ctr * 2;


                Console.WriteLine(values);
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }


    }

    ////Q2 IndexOutOfRangeException
    //    public static void Main()

    //    {
    //        try
    //        {
    //            int[] numbers = { 1, 2, 3, 4, 5, 6, };
    //            Console.WriteLine(numbers[8]);


    //        }
    //        catch (IndexOutOfRangeException ex)
    //        {
    //            Console.WriteLine(ex.ToString());
    //        }


    //    }
    //}


    //Q3 StackOverflowException

    //    static void test(int a)
    //    {
    //        Console.WriteLine(a);
    //        test(a++);
    //    }

    //    public static void Main()
    //    {
    //        try
    //        {
    //            test(0);
    //        }
    //        catch (StackOverflowException ex)
    //        {
    //            Console.WriteLine(ex.ToString());
    //        }

    //    }
    //}

    //Q4 OutOfMemoryException

    //    public static void Main()
    //    {
    //        try
    //        {
    //            string a = new string('a', int.MaxValue);
    //        }
    //        catch (OutOfMemoryException ex)
    //        {
    //            Console.WriteLine(ex.ToString());
    //        }
    //    }
    //}



    //Q5 DivideByZeroException

    //    public static void Main()
    //    {
    //        try
    //        {
    //            int a = 1;
    //            int b = 0;

    //            Console.WriteLine(a / b);
    //        }
    //        catch (DivideByZeroException ex)
    //        {
    //            Console.WriteLine(ex.ToString());
    //        }
    //    }
    //}


    //Q6 ArgumentNullException

    //    public static void Main()
    //    {
    //        try
    //        {
    //            string B;
    //            B = "string>";
    //            Console.WriteLine(B);
    //            if (B != null)
    //                throw new ArgumentNullException();
    //        }
    //        catch (ArgumentNullException ex)
    //        {
    //            Console.WriteLine(ex.ToString());
    //        }
    //    }
    //}

    //Q7 ArgumentOutOfRangeException
    //    public static void Main()
    //    {
    //        try
    //        {
    //            List<int> list = new List<int>();
    //            list.Add(1);
    //            list.Add(2);
    //            list.Add(3);
    //            list.Add(4);
    //            Console.WriteLine(list[5]);
    //        }
    //        catch (ArgumentOutOfRangeException ex)
    //        {
    //            Console.WriteLine(ex.ToString());
    //        }

    //    }
    //}




    //Q8 FormatException

    //    public static void Main()
    //    {
    //        try
    //        {
    //            int a;
    //            Console.WriteLine("hi there : ");
    //            a = Int32.Parse(Console.ReadLine());
    //        }
    //        catch (FormatException ex)
    //        {
    //            Console.WriteLine(ex.ToString());
    //        }
    //    }
    //}

    //Q9 SystemException

    //    public static void Main()
    //    {
    //        try
    //        {
    //            string A;
    //            double B;
    //            int C;

    //            Console.WriteLine("type something A ,B or C : ");
    //            Console.ReadLine();
    //            A = Convert.ToString(Console.ReadLine());
    //            B = Convert.ToDouble(A);
    //            C = Convert.ToInt32(A);
    //        }
    //        catch (SystemException ex)
    //        {
    //            Console.WriteLine(ex.ToString());
    //        }
    //    }
    //}
}


