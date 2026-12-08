using System;

namespace PersonPet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person Alex = new Person("Alex", new DateOnly(2006, 01, 22));
            Person Jiménez = new Person("Jiménez", new DateOnly(2002, 03, 05));
            Person Anthony = new Person("Anthony", new DateOnly(1995, 07, 31)); 
            
            //Console.WriteLine($"{Alex.Name} was born on {Alex.Birthday}");
            List<Person> People = new List<Person>{Alex, Jiménez, Anthony};

            Console.WriteLine(People.Count);

            Chicken Darwin = new Chicken("Darwin", 'F');
            Chicken Pollo = new Chicken("Pollo", 'M');
            Chicken Ola = new Chicken("Ola", 'X');
            Chicken Pola = new Chicken("Pola", 'F');
            Cat Boubou = new Cat("BouBou", 'F');
            Dog Boris = new Dog("Boris", 'M');
            Cat Nekko = new Cat("Nekko", 'F');

            Jiménez.Pets.Add(Darwin);
            Jiménez.Pets.Add(Pollo);
            Jiménez.Pets.Add(Ola);
            Jiménez.Pets.Add(Pola);
            Alex.Pets.Add(Boubou);
            Alex.Pets.Add(Nekko);
            Anthony.Pets.Add(Boris);

            foreach (var person in People)
            {
                Console.WriteLine($"{person.Name} and their pets: ");
                foreach (var pet in person.Pets)
                {
                    Console.WriteLine($"Pet1: {pet.Name}");
                }
            }


            Console.WriteLine();
            Console.WriteLine(Alex);
            Console.WriteLine(Darwin);
            Console.WriteLine();

            foreach (var person in People)
            {
                Console.WriteLine(person);
                foreach (var animal in person.Pets)
                {
                    Console.WriteLine($"{animal}");
                }
            }

            

            
            


            

        }
    }
}