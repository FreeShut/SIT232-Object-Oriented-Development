//// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");

using System;


namespace Program
{
    public class Program
    {
        static void Main(string[] arg)
        {




            //Q1


            double[] myArray = new double[10];



            myArray[0] = 1.0;
            myArray[1] = 1.1;
            myArray[2] = 1.2;
            myArray[3] = 1.3;
            myArray[4] = 1.4;
            myArray[5] = 1.5;
            myArray[6] = 1.6;
            myArray[7] = 1.7;
            myArray[8] = 1.8;
            myArray[9] = 1.9;


            Console.WriteLine("The element at index 0 in the array is " + myArray[0]);
            Console.WriteLine("The element at index 1 in the array is " + myArray[1]);
            Console.WriteLine("The element at index 2 in the array is " + myArray[2]);
            Console.WriteLine("The element at index 3 in the array is " + myArray[3]);
            Console.WriteLine("The element at index 4 in the array is " + myArray[4]);
            Console.WriteLine("The element at index 5 in the array is " + myArray[5]);
            Console.WriteLine("The element at index 6 in the array is " + myArray[6]);
            Console.WriteLine("The element at index 7 in the array is " + myArray[7]);
            Console.WriteLine("The element at index 8 in the array is " + myArray[8]);
            Console.WriteLine("The element at index 9 in the array is " + myArray[9]);

            Console.WriteLine("Q1 ended.");
            Console.ReadLine();

            //Q2
            int[] myarray = new int[10];
            for (int i = 0; i < 10; i++)
            {
                myarray[i] = i;
                Console.WriteLine("The element at position " + i + " in the array is " + myArray[i]);


            }
            Console.WriteLine("Q2 ended.");
            Console.ReadLine();

            //Q3
            int[] studentArray = { 87, 68, 94, 100, 83, 78, 85, 91, 76, 87 };
            int total = 0;

            for (int i = 0; i < studentArray.Length; i++)
            {
                total += studentArray[i];
            }
            Console.WriteLine("The total marks for the student is  : " + total);
            Console.WriteLine("This consist of " + studentArray.Length + "marks");
            Console.WriteLine("Therefore the average mark is " + (total / studentArray.Length));

            Console.WriteLine("Q3 ended.");
            Console.ReadLine();


            //Q4


            string[] stuNameArray = new string[6];
            Console.WriteLine("Student name: ");

            for (int i = 0; i <= 5; i++)
            {
                string name = Convert.ToString(myArray[i]);
                name = Convert.ToString(Console.ReadLine());
                stuNameArray[i] = name;

            }
            Console.WriteLine("the list of the names: ");

            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine(stuNameArray[i]);
            }

            Console.WriteLine("Q4 ended.");
            Console.ReadLine();

            //Q5

            double[] array = new double[10];
            double currentSize;
            double currentLargest = 0, currentSmallest = 0;


            Console.WriteLine("input your numbers pls : ");

            for (int i = 0; i < 10; i++)
            {

                int A = Convert.ToInt32(Console.ReadLine());

                array[i] = A;
                currentSize = array[i];

                if (currentLargest < A)
                {
                    currentLargest = A;
                }
                else if (currentLargest > A)
                {
                    currentSmallest = A;

                }
                else if (currentLargest == A)
                {
                    currentSize = A;

                }

                else
                {
                    Console.WriteLine("Error!!!");
                }

            }
            Console.WriteLine("the biggest number is : " + currentLargest);
            Console.WriteLine("the smallest number is : " + currentSmallest);

            Console.WriteLine("Q5 ended.");
            Console.ReadLine();


            //Q6

            int[,] array1 = new int[3, 4] { { 1, 2, 3, 4 }, { 1, 1, 1, 1 }, { 2, 2, 2, 2 } };
            //int value = array1[2, 3];

            for (int i = 0; i < array1.GetLength(0); i++)
            {
                for (int j = 0; j < array1.GetLength(1); j++)
                {
                    Console.WriteLine(array1[i, j] + "\t");
                }
                Console.WriteLine();
            }
           

            Console.WriteLine("Q6 ended.");
            Console.ReadLine();


            //Q7


            List<String> myStudentlist = new List<String>();
            Random ramdomValue = new Random();
            int randomNumber = ramdomValue.Next(1, 12);

            Console.WriteLine("you now need to add " + randomNumber + " students to your class list");
            for (int i = 0; i < randomNumber; i++)
            {
                Console.Write("Please enter the name of student " + (i + 1) + ":");
                myStudentlist.Add(Console.ReadLine());
                Console.WriteLine();
            }
            Console.WriteLine("the list's size is " + myStudentlist.Count());

            for (int v = 0; v < myStudentlist.Count(); v++)
            {
                Console.WriteLine(myStudentlist[v]);
            }
            Console.WriteLine("Q7 ended.");
            Console.ReadLine();


            //Q8

            //static bool Palindrome(int[] array)
            int num, r, sum = 0, t;

            Console.WriteLine("\n\n");
            Console.WriteLine("testing the number whether is palindrome or not : ");

            num = Convert.ToInt32(Console.ReadLine());

            for (t = num; num != 0; num = num / 10)
            {
                r = num % 10;
                sum = sum * 10 + r;
            }
            if (t == sum)
            {
                Console.WriteLine("Yes");
                //return true;

            }
            else
            {
                Console.WriteLine("No");
                //return false;
            }


            Console.WriteLine("Q8 ended.");
            Console.ReadLine();





            //Q9

            static List<int> Merge(List<int> list_a, List<int> list_b)
            {
                if (list_a == null)
                {
                    return list_b;
                }
                if (list_b == null)
                {
                    return list_a;
                }
                return Merge(list_a, list_b);



            }
            //static void Main(string[] args)
            //{


                List<int> K = new() { 7, 1, 2, 3, 4 };

                List<int> L = new() { 9, 6, 7, 8, 9 };
                K.AddRange(L);
                K.Sort();
                //Merge(K, L);

                foreach (int i in K)
                {
                    Console.WriteLine(i);
                }
                Console.WriteLine("Q9 ended.");
                Console.ReadLine();
            //}




            //Q10





            static int[] ArrayConversion(int[,] array)
            {
                int a = 0;
                int size = array.Length;
                int[] result = new int[size];
                for (int i = 0; i <= array.GetUpperBound(0); i++)
                {
                    for (int j = 0; j <= array.GetUpperBound(1); j++)
                    {
                        result[a++] = array[i, j];

                    }
                }
                return result;

            }



            int[,] arr =
        {
                                                    { 0, 2, 4, 0, 9, 5 },
                                                    { 7, 1, 3, 3, 2, 1 },
                                                    { 1, 3, 9, 8, 5, 6 },
                                                    { 4, 6, 7, 9, 1, 0 }
            };
            int[] finall = ArrayConversion(arr);

            foreach (int number in finall)
            {
                if (number % 2 == 0)
                {

                    //Console.WriteLine("these are even numbers." + number);
                }
                else
                {
                    Console.Write(number);
                }
                    
            }
        }
    }
}





















