using System;

namespace Methods
{
    public class Program
    {
        static void Main(string[] args)
        {
            HelloWorld();
            int a = 5;
            int b = 10;
            Optellen(a,b);
            //Console.WriteLine(OptellenEnReturn(25, 30));
            int optelsom = OptellenEnReturn(25,30) + 45;
            Console.WriteLine(optelsom);


            int[] getallen = {5, 1, 9, 8, 4, 2};
            SortEnPrint(getallen);

            int[] tweedeGetallen = {4, 1, 3};
            SortEnPrint(tweedeGetallen);

            int grootte = Convert.ToInt32(Console.ReadLine());
            int[] genereer = Fill(grootte);
            SortEnPrint(genereer);

            //SortEnPrint(Fill(grootte));

            SortEnPrint(Fill());

            string[] s = {"test", "met", "woorden"};
            Print(s);

            double[] d = {1.2, 5.8, -3.4};
            Print(d);

            
        }

        static int[] Fill(int grootte = 10)
        {
            Random r = new Random();
            int[] iets = new int[grootte];
            for (int i = 0; i < iets.Length; i++)
            {
                iets[i] = r.Next(0,101);
            }
            return iets;
        }

        static void SortEnPrint(int[] array)
        {
            Print(array);
            Array.Sort(array);
            Print(array);
        }

        static void Print(double[] array)
        {
            foreach (var item in array)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        static void Print(string[] array)
        {
            foreach (var item in array)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }


        static void Print(int[] array)
        {
            foreach (var item in array)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        static int OptellenEnReturn(int a, int b)
        {
            return a + b;
        }

        static void Optellen(int a, int b)
        {
            int som = a + b;
            Console.WriteLine(som);
        }


        static void HelloWorld()
        {
            Console.WriteLine($"Dag iedereen in deze koude dag.");
        }
    }
}