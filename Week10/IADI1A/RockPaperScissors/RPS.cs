using System;

namespace RockPaperScissors
{
    /*public enum Options
    {
        Rock, Paper, Scissors
    }*/

    public class Game
    {
        public Game(){}

        public void PlayGame()
        {
            Player P1 = new Player();
            Computer PC = new Computer();
            int bestOfNumber = 3;
            string answer = "YES";
            int maxScore = 2;

            while (answer == "YES")
            {
                while (P1.Score < maxScore && PC.Score < maxScore) // 1 4     0 5     2 3
                {
                    Console.Write($"Pick an option: Rock, Paper or Scissors --> ");
                    List<string> options = new List<string>{"Rock", "Paper", "Scissors"};
                    P1.Choice = Console.ReadLine();

                    Random r = new Random();
                    int index = r.Next(0,3);
                    Console.WriteLine($"PC pick: {options[index]}");
                    PC.Choice = options[index];

                    if ((P1.Choice == "Rock" && PC.Choice == "Scissors") ||
                    (P1.Choice == "Scissors" && PC.Choice == "Paper") ||
                    (P1.Choice == "Paper" && PC.Choice == "Rock"))
                    {
                        P1.Score++;
                    }
                    else if ((P1.Choice == "Rock" && PC.Choice == "Rock") ||
                    (P1.Choice == "Scissors" && PC.Choice == "Scissors") ||
                    (P1.Choice == "Paper" && PC.Choice == "Paper"))
                    {}
                    else
                    {
                        PC.Score++;
                    }

                    Console.WriteLine($"Score player: {P1.Score} and score PC: {PC.Score}");
                }
                bestOfNumber = bestOfNumber + 2;
                Console.Write($"Do you want to make it a best of {bestOfNumber}? (YES OR NO): ");
                answer = Console.ReadLine();
                maxScore++;
            }
            
            
        }
    }

    public class Computer
    {
        public string Choice { get; set; }
        public int Score { get; set; }
    }


    public class Player
    {
        public string Choice { get; set; }
        public int Score { get; set; }
    }
}