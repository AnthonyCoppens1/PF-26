using System;

namespace Hospital
{
    public class Building
    {
        public string Name { get; set; }
        public string Address { get; set; }

        public List<Person> Staff { get; set; } = new List<Person>();
        public List<Patient> Patients { get; set; } = new List<Patient>();

        public Building(string name, string address)
        {
            Name = name; Address = address;
        }

        public string AddPerson(Person human)
        {
            if (human is Patient)
            {
                Patients.Add((Patient)human);
                return $"Added patient {human.Name}";
            }
            else
            {
                Staff.Add(human);
                return $"Added staff {human.Name}";
            }
        }

        public string RemovePerson(Person human)
        {
            if (human is Patient)
            {
                Patients.Remove((Patient)human);
                return $"Removed patient {human.Name}";
            }
            else
            {
                Staff.Remove(human);
                return $"Removed staff {human.Name}";
            }
        }

        public void GetStaff()
        {
            List<Nurse> nurses = new List<Nurse>();
            List<Doctor> doctors = new List<Doctor>();

            foreach(var member in Staff)
            {
                if (member is Nurse)
                {
                    nurses.Add((Nurse)member);
                }
                else
                {
                    doctors.Add((Doctor)member);
                }
            }

            Console.WriteLine("DOCTORS:");
            foreach (var doctor in doctors)
            {
                Console.WriteLine(doctor);
            }

            Console.WriteLine("NURSES:");
            foreach (var nurse in nurses)
            {
                Console.WriteLine(nurse);
            }
        }

        public void GetPatients()
        {
            Console.WriteLine("PATIENTS:");
            foreach (var patient in Patients)
            {
                Console.WriteLine(patient);
            }
        }

    }
}