using System;

namespace PeopleAndPets
{
    public abstract class Pet
    {
        public string Name { get; set; }
        public string Colour { get; set; }

        public Pet(string name, string colour)
        {
            Name = name;
            Colour = colour;
        }

        public abstract string MakeSound();
    }

    public class Horse : Pet
    {
        public Horse(string name, string colour) : base(name, colour){}

        public override string MakeSound()
        {
            return "HIIIIeeeIIIee";
        }
    }


    public class Dog : Pet
    {
        public Dog(string name, string colour):base(name,colour)
        {
            Name = name;
            Colour = colour;
        }

        public override string MakeSound()
        {
            return "Woof";
        }


    }

    public class Cat : Pet
    {
        public Cat(string name, string colour):base(name, colour){}

        public override string MakeSound()
        {
            return "Meow";
        }
        //an alternative way of creating methods
        //public string Meow() => "Meow";

    }


    public class Person
    {
        // type "prop" and press tab
        public string Name { get; set; }
        private DateOnly Birthday { get; set; }
        public List<Pet> Pets { get; set; } = new List<Pet>();

        public Person(string name, DateOnly birthday)
        {
            Name = name;
            Birthday = birthday;
        }

        public override string ToString()
        {
            string s = $"{Name} has {Pets.Count} pets and they are -->\n";
            foreach (var pet in Pets)
            {
                s += $"{pet.Name} with a {pet.Colour} colour and I am a {pet.GetType().Name}\n ";
            }
            return s;
        }

    }
}