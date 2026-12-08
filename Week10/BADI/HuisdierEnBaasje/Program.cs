using System;

namespace HuisdierEnBaasje
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Baasje Erik = new Baasje("Erik", new DateOnly(2008, 09, 11));
            Baasje Victor = new Baasje("Victor", new DateOnly(2004, 09, 21));
            Baasje Britt = new Baasje("Britt", new DateOnly(2003, 06, 17));
            Baasje Eloise = new Baasje("Eloise", new DateOnly(2008, 08, 26));
            Baasje Souhayla = new Baasje("Souhayla", new DateOnly(2008, 07, 02));
            Baasje Walid = new Baasje("Walid", new DateOnly(2007, 10, 29));

            List<Baasje> Eigenaars = new List<Baasje>{Erik, Victor, Britt, Eloise, Souhayla, Walid};
            Console.WriteLine(Eloise.Geboortedatum);
            foreach(var baasje in Eigenaars)
            {
                Console.WriteLine($"{baasje.Naam} is geboren op {baasje.Geboortedatum}");
            }

            Hond Olina = new Hond("Olina", new DateOnly(2016, 01, 01));
            Hond Rocky = new Hond("Rocky", new DateOnly(2020, 03, 04));
            Kat Benji = new Kat("Benji", new DateOnly(2010, 08, 01));
            Schildpad Bobbel = new Schildpad("Bobbel", new DateOnly(1985, 07, 18));
            Schildpad Schillie = new Schildpad("Schillie", new DateOnly(2014, 03, 20));
            Kip Mimoun = new Kip("Mimoun", new DateOnly(2024, 12, 03));
            Kip WalidKip1 = new Kip("WalidKip1", new DateOnly(2021, 10, 13));

            Erik.Huisdieren.Add(Rocky);
            Victor.Huisdieren.Add(Olina);
            Britt.Huisdieren.AddRange(new Huisdier[] {Benji, Bobbel, Schillie});
            Walid.Huisdieren.Add(Mimoun);
            Walid.Huisdieren.Add(WalidKip1);

            foreach (var persoon in Eigenaars)
            {
                Console.WriteLine(persoon);
                foreach (var huisdier in persoon.Huisdieren)
                {
                    Console.WriteLine(huisdier);
                }
            }

        }
    }
}