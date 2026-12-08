using System;
using System.Security.Cryptography;


namespace HuisdierEnBaasje
{
    public class Schildpad : Huisdier
    {
        public Schildpad(string naam, DateOnly geboortedatum) : base(naam, geboortedatum){}

        public override string MaakGeluid()
        {
            return "Ooooohhhh";
        }
    }
    public class Kip : Huisdier
    {
        public Kip(string naam, DateOnly geboortedatum) : base(naam, geboortedatum){}

        public override string MaakGeluid()
        {
            return "Toktok";
        }
    }
    public class Hond : Huisdier
    {
        public Hond(string naam, DateOnly geboortedatum) : base(naam, geboortedatum){}

        public override string MaakGeluid()
        {
            return "Woef";
        }
    }
    
    public class Kat : Huisdier
    {
        public Kat(string naam, DateOnly geboortedatum) : base(naam, geboortedatum){}

        public override string MaakGeluid()
        {
            return "Miauw";
        }

    }



    public abstract class Huisdier
    {
        public string Naam { get; set; }
        private DateOnly Geboortedatum { get; set; }
        public int Leeftijd { get {return BerekenLeeftijd();} }

        public Huisdier(string naam, DateOnly geboortedatum)
        {
            Naam = naam; Geboortedatum = geboortedatum;
        }

        public override string ToString()
        {
            return $"{GetType().Name}: {Naam} is {Leeftijd} jaar oud";
        }

        public abstract string MaakGeluid();

        private int BerekenLeeftijd()
        {
            DateTime nu = DateTime.Now;
            int leeftijd = nu.Year - Geboortedatum.Year;
            if (nu.Year < Geboortedatum.Year + leeftijd)
            {
                leeftijd--;
            }
            return leeftijd;
        }

        
    }




    public class Baasje
    {
        //properties
        public string Naam { get; set; }
        public DateOnly Geboortedatum { get; set; }

        public List<Huisdier> Huisdieren {get; set;} = new List<Huisdier>();

        //constructor
        public Baasje(string naam, DateOnly geboortedatum)
        {
            Naam = naam; Geboortedatum = geboortedatum;
        }

        public override string ToString()
        {
            return $"{Naam} heeft {Huisdieren.Count} huisdieren en deze persoon is zelf geboren op {Geboortedatum}";
        }
    }
}