using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class Person : BaseEntity
    {
        public Person(string name, string surname)
        {
            Name = name;
            Surname = surname;
        }

        public string Name { get; set; }

        public string Surname { get; set; }

        public string GroupId { get; set; }

        public virtual void Show()
        {
            Console.WriteLine("Id: " + Id);
            Console.WriteLine("Name: " + Name + " " + Surname);
        }
    }
}