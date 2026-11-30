using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class Student : Person
    {
        public Student(string name, string surname, double score, string speciality)
            : base(name, surname)
        {
            Score = score;
            Speciality = speciality;
        }

        public double Score { get; set; }

        public string Speciality { get; set; }

        public override void Show()
        {
            base.Show();
            Console.WriteLine("Score: " + Score);
            Console.WriteLine("Speciality: " + Speciality);
        }
    }
}