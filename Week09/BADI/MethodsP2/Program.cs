using System;

namespace MethodsP2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int resultaat = 75;
            Console.WriteLine($"Resultaat van Dana voor EXTRA PUNTEN is: {resultaat}");
            extraPunten(ref resultaat);
            Console.WriteLine($"Resultaat van Dana NA EXTRA PUNTEN is: {resultaat}");


            int[] resultatenArray = {90};
            Console.WriteLine($"Resultaat van Dana voor EXTRA PUNTEN is: {resultatenArray[0]}");
            extraPuntenBijReferenceType(resultatenArray);
            Console.WriteLine($"Resultaat van Dana NA EXTRA PUNTEN is: {resultatenArray[0]}");


            int a = 3;
            int b = 8;
            Console.WriteLine($"a: {a} en b: {b}");
            //Wissel(ref a,ref b);
            
            (a,b,string c) = Wissel(a,b);
            Console.WriteLine($"a: {a} en b: {b}");

            (int optel, int maal) = OptellenEnVermenigvuldigen();
            Console.WriteLine($"optellen: {optel} en maal: {maal}");

            int telSOM;
            int Vermenigvuldiging;
            telENmaal(8, 12, out telSOM, out Vermenigvuldiging);

            KleineSom();
            KleineSom(1, 2, 3);
            KleineSom(15);

            KleineSom(15, z:10);

            KleineSom(y:25);


        }

        static void KleineSom(int x = 10, int y = 5, int z = 2)
        {
            Console.WriteLine(x + y + z);
        }



        static void telENmaal(int getal1, int getal2, out int telSOM, out int Vermenigvuldiging)
        {
            telSOM = getal1 + getal2;
            Vermenigvuldiging = getal1 * getal2;
        }

        static (int, int) OptellenEnVermenigvuldigen()
        {
            return (10 + 10, 10 * 10);
        }

        static (int, int, string) Wissel (int a, int b)
        {
            int temp = a;
            a = b;
            b = temp;
            return (a, b, "TEST");
        }

        /*
        static void Wissel(ref int a, ref int b)
        {
            int tijdelijk = a;
            a = b;
            b = tijdelijk;
        }*/


        static void extraPuntenBijReferenceType(int[] resultatenArray)
        {
            resultatenArray[0] = resultatenArray[0] + 5;
        }



        static void extraPunten(ref int resultaat)
        {
            resultaat = resultaat + 3;
        }
    }
}