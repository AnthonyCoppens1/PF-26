using System;

namespace RPG
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PLAY();
        }

        static void PLAY()
        {
            int playerHP = 100;
            int monsterHP = 100;
            while (playerHP > 0 && monsterHP > 0)
            {
                Console.Write($"Pick an action: 1 Attack (10-20 dmg) - 2 Heal (5-10 hp) - 3 Special (20-40 dmg) --> ");
                int action = Convert.ToInt32(Console.ReadLine());
                while (action < 1 || action > 3)
                {
                    Console.Write($"Please provide a correct option --> 1 2 or 3: ");
                    action = Convert.ToInt32(Console.ReadLine());
                }
                Console.Write($"Player's action: ");
                Choice(action, ref monsterHP, ref playerHP);
                
                Random monsterChoice = new Random();
                Console.Write($"\nMonster's action: ");
                Choice(monsterChoice.Next(4,7), ref monsterHP, ref playerHP);

                Console.WriteLine($"\nPlayer: {playerHP} and Monster: {monsterHP}\n");
            }
        }

        static void Choice(int action, ref int monsterHP, ref int playerHP)
        {
            switch (action)
            {
                //player actions
                case 1:
                    monsterHP = monsterHP - Attack();
                    break;
                case 2:
                    playerHP = playerHP + Heal();
                    break;
                case 3:
                    monsterHP = monsterHP - Special();
                    break;
                
                //monster actions
                case 4:
                    playerHP = playerHP - Attack();
                    break;
                case 5:
                    monsterHP = monsterHP + Heal();
                    break;
                case 6:
                    playerHP = playerHP - Special();
                    break;
            }
        }

        static int Attack()
        {
            Random quantity = new Random();
            Random crit = new Random();

            if (crit.Next(1,11) == 6)
            {
                int attack = quantity.Next(10,21) * 2;
                Console.Write($"Crit attack of {attack} dmg");
                return attack;
            }
            else
            {
                int attack = quantity.Next(10,21);
                Console.Write($"Attack of {attack} dmg");
                return attack;
            }
        }
        static int Heal()
        {
            Random quantity = new Random();
            Random crit = new Random();

            if (crit.Next(1,11) == 6)
            {
                int heal = quantity.Next(5,11) * 2;
                Console.Write($"Crit heal of {heal} hp");
                return heal;
            }
            else
            {
                int heal = quantity.Next(5,11);
                Console.Write($"Heal of {heal} hp");
                return heal;
            }
        }
        static int Special()
        {
            Random quantity = new Random();
            Random crit = new Random();

            if (crit.Next(1,11) == 6)
            {
                int special = quantity.Next(20,41) * 2;
                Console.Write($"Critical special of {special} dmg");
                return special;
            }
            else
            {
                int special = quantity.Next(20,41);
                Console.Write($"Special of {special} dmg");
                return special;
            }
        }
    }
}