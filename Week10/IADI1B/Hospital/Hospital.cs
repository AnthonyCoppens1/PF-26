using System;
using System.Collections.Generic;

namespace Hospital
{
    public class Building
    {
        public string Name { get; set; }
        public List<Department> Departments { get; set; }
        public List<Person> Workers { get; set; } = new List<Person>();
        public List<Patient> Patients { get; set; } = new List<Patient>();
        public string Location { get; set; }

        public Building(string name, string location)
        {
            Name = name; Location = location;
        }

        public override string ToString()
        {
            return $"HOSPITAL: {Name} located in {Location}";
        }

        public void AddPerson(Person human)
        {
            if (human is Patient)
            {
                Patients.Add((Patient)human);
            }
            else
            {
                Workers.Add((Person)human);
            }
        }

        public void GetPatients()
        {
            foreach (var patient in Patients)
            {
                Console.WriteLine(patient);
            }
        }

        public void GetWorkers()
        {
            List<Doctor> doctors = new List<Doctor>();
            List<Nurse> nurses = new List<Nurse>();
            foreach (var person in Workers)
            {
                if (person is Doctor)
                {
                    doctors.Add((Doctor)person);
                }
                else
                {
                    nurses.Add((Nurse)person);
                }
            }

            foreach (var doctor in doctors)
            {
                Console.WriteLine(doctor);
            }
            foreach (var nurse in nurses)
            {
                Console.WriteLine(nurse);
            }
        }
    }
}