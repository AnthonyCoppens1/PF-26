using System;

namespace RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Speler vs monster
            speler 100hp en monster 100hp

            keuze:
            -> aanvallen: random hoeveelheid damage 10-20
            -> heal: random hoeveelheid healed 5-10
            -> special: random hoeveelheid damage 20-40

            CRIT --> 10% kans om de gekozen actie te verdubbelen x2

            Blijven doorgaan tot 1 van de 2 zit met hp van 0

            -while (speler of monster hp > 0)
            -keuze van speler (per naam of 1, 2, 3) (gebruik een random kans 0-11 om crit te checken)
            -RANDOM keuze van het monster
            - terug naar begin en loop checken

            Random keuzeMonster = new Random();
            Methode voor Attack
            Methode voor Heal
            Methode voor Special
            */
            
            START();
        }

        static void START()
        {
            //1. input vragen (keuze vd speler) 2.getal berekenen (actie vd speler) 3 random keuze monster
            //4. getal berekenen (monster) 5.herhalen
            int spelerHP = 100;
            int monsterHP = 100;
            int limietSpeler = 2;
            int limietMonster = 2;
            while (spelerHP > 0 && monsterHP > 0)
            {
                //keuze van de speler eerst
                Console.WriteLine($"Kies je actie: 1 Aanval (10-20) - 2 Heal (5-10) - 3 Special (20-40) --> ");
                int keuze = Convert.ToInt32(Console.ReadLine());
                if (keuze > 3 || keuze <= 0)
                {
                    keuze = Convert.ToInt32(Console.ReadLine());
                }
                Console.Write($"Actie speler: ");
                Keuze(keuze, ref spelerHP, ref monsterHP, ref limietSpeler, ref limietMonster);
                Random keuzeMonster = new Random();
                Console.Write($"\nActie monster: ");
                Keuze(keuzeMonster.Next(4,7), ref spelerHP, ref monsterHP, ref limietSpeler, ref limietMonster);
                Console.WriteLine($"\nSpeler: {spelerHP} en Monster: {monsterHP}\n");
            }
        }
        static void Keuze(int keuzeGetal, ref int spelerHP, ref int monsterHP, 
        ref int limietSpeler, ref int limietMonster)
        {
            switch (keuzeGetal)
                {
                    case 1: 
                        monsterHP = monsterHP - Aanval();
                        break;
                    case 2:
                        spelerHP = spelerHP + Heal();
                        break;
                    case 3:
                        if (limietSpeler > 0)
                        {
                            monsterHP = monsterHP - Special();
                            limietSpeler--;
                            break;
                        }
                        else
                        {
                            monsterHP = monsterHP - Aanval();
                            break;
                        }
                    case 4: 
                        spelerHP = spelerHP - Aanval();
                        break;
                    case 5:
                        monsterHP = monsterHP + Heal();
                        break;
                    case 6:
                        if (limietMonster > 0)
                        {
                            spelerHP = spelerHP - Special();
                            limietMonster--;
                            break;
                        }
                        else
                        {
                            spelerHP = spelerHP - Aanval();
                            break;
                        }
                }   
        }

        static int Aanval()
        {
            Random hoeveelheid = new Random();
            Random crit = new Random();

            if (crit.Next(0,10) == 2)
            {
                int aanval = hoeveelheid.Next(10,21) * 2;
                Console.Write($"Critical aanval van: {aanval}");
                return aanval;
            }
            else
            {
                int aanval = hoeveelheid.Next(10,21);
                Console.Write($"Aanval van: {aanval}");
                return aanval;
            }
        }

        static int Heal()
        {
            Random hoeveelheid = new Random();
            Random crit = new Random();

            if (crit.Next(0,10) == 2)
            {
                int heal = hoeveelheid.Next(5,11) * 2;
                Console.Write($"Critical heal van: {heal}");
                return heal;
            }
            else
            {
                int heal = hoeveelheid.Next(5,11);
                Console.Write($"Heal van: {heal}");
                return heal;
            }
        }

        static int Special()
        {
            Random hoeveelheid = new Random();
            Random crit = new Random();

            if (crit.Next(0,10) == 2)
            {
                int special = hoeveelheid.Next(20,41) * 2;
                Console.Write($"Critical special van: {special}");
                return special;
            }
            else
            {
                int special = hoeveelheid.Next(20,41);
                Console.Write($"Special van: {special}");
                return special;
            }
        }
    }
}