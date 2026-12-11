using System;

namespace Ziekenhuis
{
    public enum Spec
    {
        Cardiovasculair, Chirurg, Oog, Tand, Voeten
    }

    public class Dokter : Mens
    {
        public Spec Specialisatie { get; set; }

        public Dokter(string naam, DateOnly geb, string geslacht, Spec specialisatie) : base(naam, geb, geslacht)
        {
            Specialisatie = specialisatie;
        }
        public override string ToString()
        {
            return $"Dokter: {Naam}, leeftijd: {Leeftijd}\n\tVolledig gespecialiseerd in {Specialisatie}";
        }
    }


    public enum Departement
    {
        Spoed, Intensieve, Paliatieve, Radiologie, Geriatrie, Pediatrie
    }

    public class Verpleegkundige : Mens
    {
        public Departement Afdeling { get; set; }

        public Verpleegkundige(string naam, DateOnly geb, string geslacht, Departement afdeling) : base(naam, geb, geslacht)
        {
            Afdeling = afdeling;
        }

        public override string ToString()
        {
            return $"Verpleegkundige: {Naam}, leeftijd: {Leeftijd}\n\tWerk op de afdeling: {Afdeling}";
        }
    }

    public class Patient : Mens
    {

        public string Ziekte { get; set; }
        public int ID { get; set; }
        public string Behandeling { get; set; }

        public Patient(string naam, DateOnly geb, string geslacht, int id, string ziekte, string behandeling) 
        : base(naam, geb, geslacht)
        {
            Ziekte = ziekte; Behandeling = behandeling; ID = id;
        }

        public override string ToString()
        {
            return $"PATIENT {ID}: {Naam}, leeftijd: {Leeftijd}\n\tProbleem: {Ziekte}\n\tBehandeling: {Behandeling}";
        }
    }


    public class Mens
    {
        public string Naam { get; set; }
        private DateOnly Geb { get; set; }
        public string Geslacht { get; set; }
        public int Leeftijd { get {return BerekenLeeftijd();} }

        public Mens()
        {
            Naam = "John Doe";
            Geb = new DateOnly(2000,1,1);
            Geslacht = "Man";
        }

        public Mens(string naam, DateOnly geb, string geslacht)
        {
            Naam = naam; Geb = geb; Geslacht = geslacht;
        }

        private int BerekenLeeftijd() //encapsulation
        {
            DateTime DatumVandaag = DateTime.Now;
            int leeftijd = DatumVandaag.Year - Geb.Year;
            if (DatumVandaag.Year < Geb.Year + leeftijd)
            {
                leeftijd--;
            }
            return leeftijd;
        }


        public override string ToString()
        {
            return $"{Naam} is een persoon uit het ziekenhuis, {Leeftijd} oud en is een {Geslacht}";
        }
    }
}