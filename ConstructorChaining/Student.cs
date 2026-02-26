using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorChaining
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Student(string name)
        {
            this.Name = name;
            Console.WriteLine(Name);
        }
        public Student(int id, string name):this(name)
        {
            this.Id = id;
            Console.WriteLine(Id);
        }
    }

}
