using System;

namespace SSP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Speler P1 = new Speler();
            Computer PC = new Computer();
            
            Spel game1 = new Spel();
            game1.Start(P1, PC);
        }
    }
}