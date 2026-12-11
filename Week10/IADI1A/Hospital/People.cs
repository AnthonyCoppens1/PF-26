using System;

namespace Hospital
{
    public enum Department
    {
        ER, ICU, Paliative, Pediatric, Maternity, Surgery, PlasticSurgery
    }

    public enum Title
    {
        RN, MP, CNA, HEADNurse
    }

    public enum Specialty
    {
        Feet, Plastic, Liposuction, Cardiovascular, Neursurgeon
    }

    public class Patient : Person
    {
        public string Problem { get; set; }
        public string Solution { get; set; }

        public Patient(string name, DateOnly birthday, string problem, string solution) : base (name, birthday)
        {
            Problem = problem; Solution = solution;
        }

        public override string ToString()
        {
            return $"PATIENT: {Name} age {Age} \n\tIssue: {Problem}\n\tSolution: {Solution}";
        }
    }


    public class Doctor : Person
    {
        public Department Spec { get; set; }
        public Specialty WhatTheyAreGoodAt { get; set; }
        

        public Doctor(string name, DateOnly birthday, Department spec, Specialty whatgood) : base(name, birthday)
        {
            Spec = spec;
            WhatTheyAreGoodAt = whatgood;
        }

        public override string ToString()
        {
            return $"DOCTOR: {Name} is {Age} years old and works in {Spec} with a specialty of {WhatTheyAreGoodAt}";
        }
    }


    public class Nurse : Person
    {
        public Department Spec { get; set; }
        public Title License { get; set; }

        public Nurse(string name, DateOnly birthday, Department spec, Title license) : base(name, birthday)
        {
            Spec = spec;
            License = license;
        }

        public override string ToString()
        {
            return $"NURSE: {Name} is {Age} years old and works in {Spec} with {License} licenses";
        }
    }


    public class Person
    {
        public string Name { get; set; }
        private DateOnly Birthday { get; set; }
        public int Age { get { return CalculateAge();}}

        public Person()
        {
            Name = "Mohammed";
            Birthday = new DateOnly(1987, 09, 01);
        }

        public Person(string name, DateOnly birthday)
        {
            Name = name; Birthday = birthday;
        }

        public int CalculateAge()
        {
            DateTime rightNow = DateTime.Now;
            int age = rightNow.Year - Birthday.Year;
            if (rightNow.Year < Birthday.Year + age)
            {
                age --;
            }

            return age;
        }

        public override string ToString()
        {
            return $"{Name} is {Age} years old!";
        }
    }
}