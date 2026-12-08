using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Hospital
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Person Anthony = new Person("Anthony", 'M', new DateOnly(1995, 07, 31), "A-");
            Person Alex = new Person("Alex", 'M', new DateOnly(2005, 01, 22), "AB+");
            Person Jiménez = new Person("Jiménez", 'M', new DateOnly(2000, 03, 05), "O+");
            Person Bilal = new Person("Bilal", 'M', new DateOnly(1990, 05, 20), "B-");
            Person John = new Person();

            Console.WriteLine(Anthony.Name);
            Console.WriteLine($"{Alex.Name} and {Jiménez.Name} have the gender of {Alex.Gender}");
            Console.WriteLine(Bilal);*/

            Doctor Jiménez = new Doctor("Jiménez", 'M', new DateOnly(2000, 03, 05), "O+", WhatTheyAreGoodAt.Cardiology);
            Jiménez.Uniform.AddRange(new Clothing[]{Clothing.Skirt, Clothing.Hat, Clothing.Gloves});

            Doctor Harkirat = new Doctor("Harkirat", 'M', new DateOnly(2006, 09, 23), "O+", WhatTheyAreGoodAt.Neurosurgeon);
            Harkirat.Uniform.AddRange(new Clothing[]{Clothing.Vest, Clothing.LabCoat, Clothing.Gloves, Clothing.Hat, Clothing.Pants, Clothing.Socks});

            Patient Khadija = new Patient("Khadija", 'F', new DateOnly(2007, 10, 29), "A+", 
            "Broken leg", "Operate the leg and hope it heals well");

            Patient Bilal = new Patient("Bilal", 'M', new DateOnly(1990, 05, 20), "B-", 
            "Hair transplant went wrong, almost died in Turkey and failed the first time with scissors",
            "Shave and cry over all the lost money and HAIR");

            Nurse Anthony = new Nurse("Anthony", 'M', new DateOnly(1995, 07, 31), "A-", Department.Maternity);
            Anthony.Uniform.AddRange(new Clothing[]{Clothing.ScrubTop, Clothing.LabCoat, Clothing.Pants});

            Nurse Alex = new Nurse("Alex", 'M', new DateOnly(2005, 01, 22), "AB+", Department.Lab);
            Alex.Uniform.AddRange(new Clothing[]{Clothing.TShirt, Clothing.Socks});

            List<Person> PeopleInHospital = new List<Person>{Jiménez, Harkirat, Khadija, Bilal, Anthony, Alex};
            foreach (var person in PeopleInHospital)
            {
                Console.WriteLine(person);
            }
            Console.WriteLine("---------------------------");

            Building AZSintMaarten = new Building("AZ Sint Maarten", "Mechelen");
            foreach (var person in PeopleInHospital)
            {
                AZSintMaarten.AddPerson(person);
            }
            
            Doctor FeetLover = new Doctor("Mr Feet", 'F', new DateOnly(1960, 01, 01), "F++", WhatTheyAreGoodAt.Plastic);
            FeetLover.Uniform.AddRange(new Clothing[]{Clothing.Socks});
            AZSintMaarten.AddPerson(FeetLover);

            Console.WriteLine(AZSintMaarten);
            AZSintMaarten.GetWorkers();
            Console.WriteLine($"---");
            AZSintMaarten.GetPatients();
        }
    }
}