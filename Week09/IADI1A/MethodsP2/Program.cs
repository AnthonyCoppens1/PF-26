using System;

namespace MethodsP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //difference between passing by value and passing by reference
            int studentGrade = 75;
            Console.WriteLine($"Grade before any extra credits: {studentGrade}");
            ExtraCredits(ref studentGrade);
            Console.WriteLine($"Grade AFTER any extra credits: {studentGrade}");


            int[] studentGradeFromArray = {80};
            Console.WriteLine($"Grade before any extra credits: {studentGradeFromArray[0]}");
            Extra(studentGradeFromArray);
            Console.WriteLine($"Grade AFTER any extra credits: {studentGradeFromArray[0]}");


            int a = 10;
            int b = 5;
            Console.WriteLine($"a: {a} and b: {b}");
            //Swap(ref a, ref b);
            (a,b) = SwapEverything(a,b);
            Console.WriteLine($"AFTER CHANGE a: {a} and b: {b}");


            int add;
            int multiply;
            AddandMultiply(10, 20, out add, out multiply);

            
            CALC(17, z: 20);
            CALC(z:-5);
        }

        static void CALC(int x = 2, int y = 7, int z = 15)
        {
            Console.WriteLine(x + y + z);
        }

        static void AddandMultiply(int a, int b, out int added, out int multiplied)
        {
            added = a + b;
            multiplied = a * b;
        }

        static (int, int) SwapEverything(int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;
            return (a,b);
        }

        static void Swap(ref int a, ref int b)
        {
            int temp = a;
            a = b;
            b = temp;
        }




        static void Extra(int[] studentGradeFromArray)
        {
            studentGradeFromArray[0] += 3;
        }


        static void ExtraCredits(ref int studentGrade)
        {
            studentGrade += 3;
        }
    }
}