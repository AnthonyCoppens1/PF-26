using System;

namespace Oefening
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //schrijf een programma dat een string van getallen splitst in een array van gehele getallen
            //en vervolgens de getallen optelt. Werk hiervoor met methods.

            //WAT BINNENKOMT VAN GEBRUIKER: "18 -5 3 2 -7" --> {"18", "-5", "3", "2", "-7"}
            // --> int[] getallen = {18, -5, 3, 2, -7} --> SOM
            //Optellen als Method
            //SplitsenEnOmzetten als Method
            

            string getallen = Console.ReadLine();
            //Optellen(SplitsenEnOmzetten(getallen));

            int[] nogNietOpgeteld = SplitsenEnOmzetten(getallen);
            Optellen(nogNietOpgeteld);
            
        }

        static void Optellen(int[] nogNietOpgeteld)
        {
            int som = 0;
            foreach (var getal in nogNietOpgeteld)
            {
                som += getal;
            }
            Console.WriteLine(som);
        }

        static int[] SplitsenEnOmzetten(string getallen)
        {
            string[] opgesplitst = getallen.Split();
            int[] omgezet = new int[opgesplitst.Length];
            //omgezet = Array.ConvertAll(opgesplitst, Convert.ToInt32);

            for (int i = 0; i < omgezet.Length; i++)
            {
                omgezet[i] = Convert.ToInt32(opgesplitst[i]);
            }

            return omgezet;
        }

        
    }
}