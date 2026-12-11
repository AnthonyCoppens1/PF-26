using System;

namespace RockPaperScissors
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //we also add the option to extend the game!
            Game RPS = new Game();
            RPS.PlayGame();
        }
    }
}