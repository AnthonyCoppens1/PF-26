using System;

namespace PersonPet
{
    public abstract class Pet
    {
        public string Name { get; set; }
        public char Gender {get; set; }

        public Pet(string name, char gender)
        {
            Name = name;
            Gender = gender;
        }

        public abstract string MakeNoise();

        public override string ToString()
        {
            return $"{Name} and I am a {GetType().Name}";
        }
    }

    public class Chicken : Pet //INHERITANCE
    {
        public Chicken(string name, char gender): base(name, gender){}

        public override string MakeNoise()
        {
            return "PioPio";
        }

        //public string PioPio() => "PioPio"; --> also a possibility to create methods
    }

    public class Cat : Pet
    {
        public Cat(string name, char gender):base(name,gender){}

        public override string MakeNoise()
        {
            return "Meow";
        }
    }

    public class Dog : Pet
    {
        public Dog(string name, char gender):base(name,gender){}

        public override string MakeNoise()
        {
            return "Woof";
        }
    }


    public class Person
    {
        //properties
        // can also use --> prop followed by a tab
        public string Name {get; set; }
        private DateOnly Birthday { get; set; }
        public int Age { get {return CanculatedAge();} }
        public List<Pet> Pets { get; set; } = new();


        //creating a constructor
        public Person(string name, DateOnly birthday)
        {
            Name = name;
            Birthday = birthday;
        }



        private int CanculatedAge()
        {
            DateTime now = DateTime.Now;
            int age = now.Year - Birthday.Year;
            if (now.Year < Birthday.Year + age)
            {
                age--;
            }
            return age;

        }

        public override string ToString()
        {
            return $"{Name} and I am born on {Birthday} with an age of {Age}";
        }
        
    }
}