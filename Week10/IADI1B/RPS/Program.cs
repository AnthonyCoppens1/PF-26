using System;
using System.Security.Cryptography.X509Certificates;

namespace RPS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PlayGame();
        }

        static void PlayGame()
        {
            COMP pc = new COMP();
            Player p1 = new Player();

            while (pc.Score < 3 && p1.Score < 3)
            {
                Console.WriteLine($"\ntype 0 for rock, 1 for paper and 2 for scissor");
                Console.Write($"Your action: ");
                string turn = p1.Turn();
                Console.Write($"PC action: ");
                string turnPC = pc.Turn();
                Console.Write(turnPC);

                ScoreTracker(turn, turnPC, ref p1, ref pc);
                Console.WriteLine($"\nScore player {p1.Score} and pc {pc.Score}");

            }
        }

        static void ScoreTracker(string turnPlayer, string turnPC, ref Player p1, ref COMP pc)
        {
            if ((turnPlayer == "Rock" && turnPC == "Scissor")|| 
            (turnPlayer == "Paper" && turnPC == "Rock")|| 
            (turnPlayer == "Scissor" && turnPC == "Paper"))
            {
                p1.Score++;
            }
            else if ((turnPlayer == "Rock" && turnPC == "Rock")|| 
            (turnPlayer == "Paper" && turnPC == "Paper")|| 
            (turnPlayer == "Scissor" && turnPC == "Scissor")){}
            else
            {
                pc.Score++;
            }
        }
    }
}