using System;

namespace SSP
{
    public enum Optie
    {
        schaar = 0, steen = 1, papier = 2
    }

    public class Speler
    {
        public Optie Keuze { get; set; }
        public int Score {get; set;} = 0;

        public Speler(){}
    }

    public class Computer
    {
        public Optie Keuze { get; set; }
        public int Score {get; set;} = 0;
        public Random r { get; set; } = new Random();
        public Computer(){}
    }

    public class Spel
    {
        public Spel(){}

        public void Start(Speler p1, Computer pc)
        {
            while(p1.Score < 2 && pc.Score < 2)
            {
                //keuze van de speler
                Console.Write($"Kies een move: 0 - Schaar, 1 - Steen, 2 - Papier --> ");
                int keuze = Convert.ToInt32(Console.ReadLine());
                p1.Keuze = (Optie)keuze;

                //keuze computer automatisch berekenen
                pc.Keuze = (Optie)pc.r.Next(0,3);
                Console.WriteLine($"Keuze pc: {pc.Keuze}");

                //score updaten
                UpdateScore(p1, pc);
                Console.WriteLine($"Score speler: {p1.Score} - pc: {pc.Score}");
            }
        }

        public void UpdateScore(Speler p1, Computer pc)
        {
            if ((p1.Keuze == Optie.schaar && pc.Keuze == Optie.papier) || 
            (p1.Keuze == Optie.papier && pc.Keuze == Optie.steen) || 
            (p1.Keuze == Optie.steen && pc.Keuze == Optie.schaar))
            {
                p1.Score++;
            }
            else if ((p1.Keuze == Optie.schaar && pc.Keuze == Optie.schaar) || 
            (p1.Keuze == Optie.papier && pc.Keuze == Optie.papier) || 
            (p1.Keuze == Optie.steen && pc.Keuze == Optie.steen)){}
            else
            {
                pc.Score++;
            }
        }
    }
}