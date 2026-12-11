using System;

namespace Ziekenhuis
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Mens Anthony = new Mens("Anthony Coppens", new DateOnly(1995, 07,31), "Man");
            Mens John = new Mens();*/
            int IDCounter = 0;
            Patient Mathias = new Patient("Mathias", new DateOnly(2005, 03, 13), "Man", IDCounter++, 
            "Gebroken voet, gevallen met de brommer, ijs want het was glad",
            "Gips");

            Dokter Eloise = new Dokter("Eloise", new DateOnly(2008, 08, 26), "Vrouw", Spec.Oog);
            Verpleegkundige Britt = new Verpleegkundige("Britt", new DateOnly(2003, 06, 17), "Vrouw", Departement.Radiologie);
            Patient Adam = new Patient("Adam", new DateOnly(2003, 07, 10), "Man", IDCounter++,
            "Hartaanval door te veel cafeïne", "Pacemaker");

            Verpleegkundige Anthony = new Verpleegkundige("Anthony", new DateOnly(1995, 07, 31), "Man", Departement.Spoed);

            List<Mens> Mensen = new List<Mens>(){Mathias, Eloise, Britt, Adam, Anthony};
            foreach(var persoon in Mensen)
            {
                Console.WriteLine(persoon);
            }



            ZH AZSintMaarten = new ZH("AZ Sint Maarten", "Mechelen");
            foreach(var persoon in Mensen)
            {
                AZSintMaarten.VoegToe(persoon);
            }
            Console.WriteLine("---------------");
            Patient Erik = new Patient("Erik", new DateOnly(2000, 01, 01), "Man", IDCounter++, 
            "Praat te veel", "Ducttape");
            Dokter Jana = new Dokter("Janan", new DateOnly(2004, 09, 28), "Vrouw", Spec.Voeten);

            AZSintMaarten.VoegToe(Erik);
            AZSintMaarten.VoegToe(Jana);

            Console.WriteLine(AZSintMaarten);
            AZSintMaarten.ZoekPatienten();
            AZSintMaarten.ZoekPersoneel();

            Console.WriteLine("---------------");
            AZSintMaarten.Verwijder(Mathias);
            AZSintMaarten.ZoekPatienten();

        }
    }
}