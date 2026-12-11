using System;

namespace Hospital
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person Mohammed = new Person();
            Console.WriteLine(Mohammed.Name);
            
            Nurse Anthony = new Nurse("Anthony", new DateOnly(1995, 07, 31), Department.Maternity, Title.HEADNurse);
            Patient Daniils = new Patient("Daniils", new DateOnly(2007,08,09), 
            "I tore my ACL doing sports (basketball), by jumping in the hoop myself instead of throwing the ball",
            "Knee surgery, the took a joint from my hamstring :'( ");
            Doctor Astghik = new Doctor("Astghik", new DateOnly(2006, 03, 17), Department.PlasticSurgery, Specialty.Liposuction);
            Doctor Milton = new Doctor("Milton", new DateOnly(2005, 06, 21), Department.Pediatric, Specialty.Feet);
            Nurse Illia = new Nurse("Illia", new DateOnly(2008,11,18), Department.Surgery, Title.CNA);
            Patient Hanne = new Patient("Hanne", new DateOnly(2005,02,24), 
            "Broken ribs because of a car crash I caused myself by trying to flip the car like I saw in a redbull commercial",
            "Metal ribcage");

            List<Person> peopleInMyHospital = new List<Person>{Anthony, Daniils, Astghik, Milton, Illia, Hanne};
            foreach (var person in peopleInMyHospital)
            {
                Console.WriteLine(person);
            }

            Console.WriteLine("--------------------");
            Building ThomasMore = new Building("Thomas More", "Mechelen");
            Doctor Sofiia = new Doctor("Sofiia", new DateOnly(2008,09,11), Department.ER, Specialty.Neursurgeon);


            foreach (var person in peopleInMyHospital)
            {
                ThomasMore.AddPerson(person);
            }
            ThomasMore.AddPerson(Sofiia);

            ThomasMore.GetPatients();
            ThomasMore.GetStaff();
            

            
        }
    }
}