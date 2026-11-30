using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class Teacher : Person
    {
        public Teacher(string name, string surname, int age, int experience, string speciality, double salary)
            : base(name, surname)
        {
            Age = age;
            Experience = experience;
            Speciality = speciality;
            Salary = salary;
        }

        public int Age { get; set; }

        public int Experience { get; set; }

        public string Speciality { get; set; }

        public double Salary { get; set; }

        public override void Show()
        {
            base.Show();
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("Experience: " + Experience);
            Console.WriteLine("Speciality: " + Speciality);
            Console.WriteLine("Salary: " + Salary);
        }
    }
}