using System;

namespace RPS
{    
    public class COMP
    {
        public Random r { get; set; } = new Random();
        public string Move { get; set; }
        public int Score { get; set; }

        public COMP(){}

        public string Turn()
        {
            List<string> Moves = new List<string>{"Rock", "Paper", "Scissor"};
            Move = Moves[r.Next(0,3)];
            return Move;
        }


    }
    public class Player
    {
        public string Move { get; set; }
        public int Score { get; set; }

        public Player(){}

        public string Turn()
        {
            List<string> Moves = new List<string>{"Rock", "Paper", "Scissor"};
            int index = Convert.ToInt32(Console.ReadLine());
            Move = Moves[index];
            return Move;
        }
    }
}