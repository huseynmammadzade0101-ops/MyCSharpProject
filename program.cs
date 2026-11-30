using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Academy academy = new Academy("StepIT Academy");

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Yeni Group yarat");
                Console.WriteLine("2. Butun Group-lari goster");
                Console.WriteLine("0. Cixis");
                Console.Write("Secim: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Group adi: ");
                    string groupName = Console.ReadLine();

                    Console.WriteLine("--- Muellim elave et ---");
                    Teacher teacher = CreateTeacher();
                    Group group = academy.CreateGroup(groupName, teacher);

                    while (true)
                    {
                        Console.WriteLine();
                        Console.WriteLine("1. Yeni telebe elave et");
                        Console.WriteLine("2. Cixis et");
                        Console.Write("Secim: ");
                        string studentChoice = Console.ReadLine();

                        if (studentChoice == "1")
                        {
                            Student student = CreateStudent();
                            academy.AddStudent(group, student);
                        }
                        else if (studentChoice == "2")
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Yanlis secim!");
                        }
                    }
                }
                else if (choice == "2")
                {
                    academy.ShowAllGroups();
                }
                else if (choice == "0")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Yanlis secim!");
                }
            }
        }

        static Teacher CreateTeacher()
        {
            Console.Write("Fullname (Ad Soyad): ");
            string fullname = Console.ReadLine();
            string[] parts = fullname.Split(' ');
            string name = parts[0];
            string surname = parts[1];

            Console.Write("Age: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Experience: ");
            int experience = int.Parse(Console.ReadLine());

            Console.Write("Speciality: ");
            string speciality = Console.ReadLine();

            Console.Write("Salary: ");
            double salary = double.Parse(Console.ReadLine());

            Teacher teacher = new Teacher(name, surname, age, experience, speciality, salary);
            return teacher;
        }

        static Student CreateStudent()
        {
            Console.Write("Fullname (Ad Soyad): ");
            string fullname = Console.ReadLine();
            string[] parts = fullname.Split(' ');
            string name = parts[0];
            string surname = parts[1];

            Console.Write("Score: ");
            double score = double.Parse(Console.ReadLine());

            Console.Write("Speciality: ");
            string speciality = Console.ReadLine();

            Student student = new Student(name, surname, score, speciality);
            return student;
        }
    }
}