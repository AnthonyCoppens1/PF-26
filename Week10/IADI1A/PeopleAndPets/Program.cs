using System;
using System.ComponentModel;


namespace PeopleAndPets
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //HERE EVERYTHING COMES AND LEAVES
            Person Robbe = new Person("Robbe", new DateOnly(2006, 08, 14));
            Person Juliana = new Person("Juliana", new DateOnly(2002, 02, 05));
            Person Celia = new Person("Celia", new DateOnly(2009, 06, 29));
            Person Hanne = new Person("Hanne", new DateOnly(2005, 02, 24));
            Person Anthony = new Person("Anthony", new DateOnly(1995, 07, 31));


            Console.WriteLine(Celia.Name);
            Console.WriteLine($"{Hanne.Name} was born on some day");

            List<Person> People = new List<Person>{Robbe, Juliana, Celia, Hanne, Anthony};
            Person Daniils = new Person("Daniils", new DateOnly(2007,08,09));
            People.Add(Daniils);

            foreach (var person in People)
            {
                Console.WriteLine($"{person.Birthday}");
            }

            Cat Perry = new Cat("Perry", "Grayish Brown");
            Cat Snoet = new Cat("Snoet", "Black and white");
            Dog Alaska = new Dog("Alaska", "Black");
            Dog Jacko = new Dog("Jacko", "Black");
            Dog Jackie = new Dog("Jackie", "White and brown");
            Horse Legenda = new Horse("Legenda", "Brown");
            Horse Aquarela = new Horse("Aquarela", "Amber");
            

            Juliana.Pets.Add(Jacko);
            Juliana.Pets.Add(Alaska);
            Juliana.Pets.Add(Legenda);
            Juliana.Pets.Add(Aquarela);

            Console.WriteLine($"{Juliana.Name} has {Juliana.Pets.Count} pets and their names are:");
            foreach (var pet in Juliana.Pets)
            {
                Console.WriteLine($"{pet.Name} and it has the colour: {pet.Colour}");
            }

            Console.WriteLine();
            Robbe.Pets.Add(Perry);
            Hanne.Pets.Add(Snoet);
            Celia.Pets.Add(Jackie);
            

            foreach( var person in People)
            {
                Console.WriteLine(person);
            }
            
            
            
        }
    }
}