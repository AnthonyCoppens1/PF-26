using System;

namespace Ziekenhuis
{
    public class ZH
    {
        public string Naam { get; set; }
        public string Adres { get; set; }
        public List<Patient> Patienten { get; set; } = new List<Patient>();
        public List<Mens> Personeel { get; set; } = new List<Mens>();


        public ZH(string naam, string adres)
        {
            Naam = naam; Adres = adres;
        }

        public void VoegToe(Mens mens)
        {
            if (mens is Patient)
            {
                Patienten.Add((Patient)mens);
            }
            else
            {
                Personeel.Add(mens);
            }
        }

        public void Verwijder(Mens mens)
        {
            if (mens is Patient)
            {
                Patienten.Remove((Patient)mens);
            }
            else
            {
                Personeel.Remove(mens);
            }
        }

        public override string ToString()
        {
            return $"Ziekenhuis: {Naam} gelegen in {Adres}";
        }

        public void ZoekPersoneel()
        {
            List<Dokter> dokters = new List<Dokter>();
            List<Verpleegkundige> verpleegkundigen = new List<Verpleegkundige>();

            foreach(var persoon in Personeel)
            {
                if (persoon is Dokter)
                {
                    dokters.Add((Dokter)persoon);
                }
                else
                {
                    verpleegkundigen.Add((Verpleegkundige)persoon);
                }
            }

            foreach(var dokter in dokters)
            {
                Console.WriteLine(dokter);
            }

            foreach(var verpleegdkundige in verpleegkundigen)
            {
                Console.WriteLine(verpleegdkundige);
            }

        }


        public void ZoekPatienten()
        {
            foreach(var patient in Patienten)
            {
                Console.WriteLine(patient);
            }
        }
    }
}