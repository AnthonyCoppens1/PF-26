using System;

namespace Ziekenhuis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Mens Anthony = new Mens("Anthony Coppens", new DateOnly(1995, 07,31));
            Mens John = new Mens();
        }
    }
}