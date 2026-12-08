using System;

namespace Ziekenhuis
{
    public class Dokter : Mens
    {
        public string Specialisatie { get; set; }

        public Dokter(string naam, DateOnly geb, string specialisatie) : base(naam, geb)
        {
            Specialisatie = specialisatie;
        }
    }

    public class Verpleegkundige : Mens
    {
        public string Afdeling { get; set; }

        public Verpleegkundige(string naam, DateOnly geb, string afdeling) : base(naam, geb)
        {
            Afdeling = afdeling;
        }
    }

    public class Patient : Mens
    {
        public string Ziekte { get; set; }
        public int ID { get; set; }
        public string Behandeling { get; set; }

        public Patient(string naam, DateOnly geb, string ziekte, string behandeling) : base(naam, geb)
        {
            Ziekte = ziekte; Behandeling = behandeling;
        }
    }


    public class Mens
    {
        public string Naam { get; set; }
        public DateOnly Geb { get; set; }

        public Mens()
        {
            Naam = "John Doe";
            Geb = new DateOnly(2000,1,1);
        }

        public Mens(string naam, DateOnly geb)
        {
            Naam = naam; Geb = geb;
        }

        public override string ToString()
        {
            return $"{Naam} is een persoon uit het ziekenhuis";
        }
    }
}