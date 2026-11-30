using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class Academy : BaseEntity
    {
        public string Name { get; set; }

        public List<Group> Groups { get; set; }

        public List<Teacher> Teachers { get; set; }

        public List<Student> Students { get; set; }

        public Academy(string name)
        {
            Name = name;
            Groups = new List<Group>();
            Teachers = new List<Teacher>();
            Students = new List<Student>();
        }

        public Group CreateGroup(string groupName, Teacher teacher)
        {
            Group group = new Group(groupName, teacher.Id);
            teacher.GroupId = group.Id;

            Groups.Add(group);
            Teachers.Add(teacher);
            return group;
        }

        public void AddStudent(Group group, Student student)
        {
            student.GroupId = group.Id;
            Students.Add(student);
        }

        public void ShowAllGroups()
        {
            if (Groups.Count == 0)
            {
                Console.WriteLine("Group yoxdur!");
                return;
            }

            foreach (Group group in Groups)
            {
                Console.WriteLine("---------------");
                Console.WriteLine("Group: " + group.Name);

                Console.WriteLine("--- Muellim ---");
                foreach (Teacher teacher in Teachers)
                {
                    if (teacher.Id == group.TeacherId)
                    {
                        teacher.Show();
                    }
                }

                Console.WriteLine("--- Telebeler ---");
                foreach (Student student in Students)
                {
                    if (student.GroupId == group.Id)
                    {
                        student.Show();
                        Console.WriteLine("-----------");
                    }
                }
            }
        }
    }
}