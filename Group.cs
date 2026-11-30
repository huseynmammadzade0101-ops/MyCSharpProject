using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class Group : BaseEntity
    {
        public Group(string name, string teacherId)
        {
            Name = name;
            TeacherId = teacherId;
        }

        public string Name { get; set; }

        public string TeacherId { get; set; }
    }
}