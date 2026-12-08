using System;
using System.Collections.Generic;

namespace Hospital
{
    public enum Clothing
    {
        Pants, Socks, Vest, Hat, Gloves, TShirt, Skirt, LabCoat, ScrubTop
    }

    public enum WhatTheyAreGoodAt
    {
        Cardiology, Neurosurgeon, Feet, Plastic, Dermatology, Liposuction, Psychiatry, Gynaecology
    }

    public class Doctor : Person
    {
        public List<Clothing> Uniform {get; set;} = new List<Clothing>();
        public WhatTheyAreGoodAt Specialty { get; set; }

        public Doctor(string name, char gender, DateOnly birth, string blood, WhatTheyAreGoodAt specialty
        ) : base(name, gender, birth, blood)
        {
            Specialty = specialty;
        }

        public override string ToString()
        {
            string s = $"Doctor: {Name} - {Age}\n";
            s += $"-> Specialty: {Specialty}\n-> Clothing: ";
            for (int i = 0; i < Uniform.Count-1; i++)
            {
                s += $"{Uniform[i]} / ";
            }
            s += $"{Uniform[Uniform.Count-1]}";
            return s;
        }
    }

    public enum Department
    {
        EmergencyRoom, OperationArea, Radiology, ICU, Palliative, Maternity, Lab, Rehab

    }

    public class Nurse : Person
    {
        public List<Clothing> Uniform {get; set;} = new List<Clothing>();
        public Department Space { get; set; }

        public Nurse(string name, char gender, DateOnly birth, string blood, Department space
        ) : base(name, gender, birth, blood)
        {
            Space = space;
        }

        public override string ToString()
        {
            string s = $"NURSE: {Name} - {Age}\n";
            s += $"-> Department: {Space}\n-> Clothing: ";
            for (int i = 0; i < Uniform.Count-1; i++)
            {
                s += $"{Uniform[i]} / ";
            }
            s += $"{Uniform[Uniform.Count-1]}";
            return s;
        }
    }

    public class Patient : Person
    {
        public string Issue { get; set; }
        public string Treatment { get; set; }

        public Patient(string name, char gender, DateOnly birth, string blood, string issue, string treatment
        ) : base(name, gender, birth, blood)
        {
            Issue = issue;
            Treatment = treatment;
        }

        public override string ToString()
        {
            string s = $"PATIENT: {Name} - {Age}\n";
            s += $"-> Issue: {Issue}\n-> Treatment: {Treatment}";
            return s;
        }
    }


    public class Person
    {
        public string Name { get; set; }
        public char Gender { get; set; }
        private DateOnly Birth { get; set; }
        private string Blood { get; set; }

        public int Age {get {return CalcAge();}}
        /*public int Age 
        {
            get 
            {
                return CalcAge();
            }
            set
            {
                //code to execute whenever you have to set
            }
        }*/

        public Person()
        {
            Name = "John Doe";
            Gender = 'M';
            Birth = new DateOnly(2000,1,1);
            Blood = "O+";
        }

        public Person(string name, char gender, DateOnly birth, string blood)
        {
            Name = name; Gender = gender; Birth = birth; Blood = blood;
        }

        private int CalcAge()
        {   
            DateTime rightNow = DateTime.Now;
            int age = rightNow.Year - Birth.Year;
            if (rightNow.Year < Birth.Year)
            {
                age--;
            }

            return age;
        }   


        public override string ToString()
        {
            return $"{Name} - {Gender} was born on {Birth} and has bloodtype: {Blood}";
        }


    }
}