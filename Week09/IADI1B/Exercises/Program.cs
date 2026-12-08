using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Using methods create the following:
            - read in a bunch of numbers as a string

            Then --> Make one or multiple methods that
            - split the numbers into an array
            - convert the given numbers so you can count with them
            - add the numbers up and print them out

            MAIN:
            string numbers = Console.ReadLine();
            ArrayConverterAndSum(numbers);

            */

            /*string numbers = Console.ReadLine();
            ArrayConverterAndSum(numbers);*/


            /*
            Second one: RPG BATTLER (player hp vs monster hp --> attack / heal / specialattack)
            Loop the battle up until your hp or the monster's hp goes down to 0

            HP PLAYER: 100
            HP MONSTER: 100
            Attack: random between 10-20
            Heal: random between 5-10
            SpecialAttack: 20-40

            Crit?? 10% chance to double next action (happens randomly)
            */


            PLAY();
        }

        static void PLAY()
        {
            int playerHP = 100;
            int monsterHP = 100;

            while (playerHP > 0 && monsterHP > 0)
            {
                Console.Write($"Pick an action: 1 Attack (10-20 dmg) - 2 Heal (5-10 hp) - 3 Special (20-40 dmg) --> ");
                int choice = Convert.ToInt32(Console.ReadLine());
                while (choice < 1 || choice >= 4)
                {
                    Console.Write($"Pick a number between 1, 2 and 3: ");
                    choice = Convert.ToInt32(Console.ReadLine());
                }
                Console.Write($"Player action: ");
                Choice(choice, ref playerHP, ref monsterHP);

                Console.Write($"\nMonster action: ");
                Random mChoice = new Random();
                Choice(mChoice.Next(4,7), ref playerHP, ref monsterHP);
                Console.WriteLine($"\nPlayer: {playerHP} and Monster: {monsterHP}\n");


            }
        }

        static void Choice(int Action, ref int PHP, ref int MHP)
        {
            switch (Action)
            {
                case 1: 
                    MHP = MHP - Attack();
                    break;
                case 2: 
                    PHP = PHP + Heal();
                    break;
                case 3: 
                    MHP = MHP - Special();
                    break;
                case 4: 
                    PHP = PHP - Attack();
                    break;
                case 5: 
                    MHP = MHP + Heal();
                    break;
                case 6: 
                    PHP = PHP - Special();
                    break;
            }
        }

        static int Attack()
        {
            Random quantity = new Random();
            Random crit = new Random();
            if (crit.Next(1,11) == 1)
            {
                int att = quantity.Next(10,21) * 2;
                Console.Write($"Attack crit of {att} dmg");
                return att;
            }
            else
            {
                int att = quantity.Next(10,21);
                Console.Write($"Attack of {att} dmg");
                return att;
            }
        }

        static int Heal()
        {
            Random quantity = new Random();
            Random crit = new Random();
            if (crit.Next(1,11) == 1)
            {
                int heal = quantity.Next(5,11) * 2;
                Console.Write($"Critical heal of {heal} hp");
                return heal;
            }
            else
            {
                int heal = quantity.Next(5,11);
                Console.Write($"heal of {heal} hp");
                return heal;
            }
        }

        static int Special()
        {
            Random quantity = new Random();
            Random crit = new Random();
            if (crit.Next(1,11) == 1)
            {
                int special = quantity.Next(20,41) * 2;
                Console.Write($"Special crit of {special} dmg");
                return special;
            }
            else
            {
                int special = quantity.Next(20,41);
                Console.Write($"Special of {special} dmg");
                return special;
            }
        }





















        static void ArrayConverterAndSum(string numbers)
        {
            //Console.WriteLine(SUM(SplitAndConvert(numbers)));
            int[] converted = SplitAndConvert(numbers);
            int calculated = SUM(converted);
            Console.WriteLine(calculated);
        }

        static int SUM(int[] N)
        {
            int sum = 0;
            foreach (int number in N)
            {
                sum += number;
            }

            return sum;
        }

        static int[] SplitAndConvert(string s)
        {
            string[] splitNumbersString = s.Split();
            //alternativer to the full looped conversion below
            //int[] splitNumbersINT = Array.ConvertAll(splitNumbersString, Convert.ToInt32);

            int[] splitNumbersINT = new int[splitNumbersString.Length];

            for (int i = 0; i < splitNumbersString.Length; i++)
            {
                splitNumbersINT[i] = Convert.ToInt32(splitNumbersString[i]);
            }

            return splitNumbersINT;
        }
    }
}