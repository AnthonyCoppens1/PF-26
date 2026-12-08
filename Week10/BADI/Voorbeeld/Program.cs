using System;

namespace ExamenVragen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Examen vragen = new Examen();
            switch (Console.ReadLine())
            {
                case "A":
                    vragen.ExamenVraag1();
                    break;
                case "B":
                    vragen.ExamenVraag2();
                    break;
            }
        }
    }
}