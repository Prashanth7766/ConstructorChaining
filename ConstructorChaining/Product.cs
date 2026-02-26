using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConstructorChaining
{
    public class Product
    {
        public int Id { get; set; }
        public Product(int id)
        {
            this.Id = id;
            Console.WriteLine(Id);
        }
    }
    public class Laptop : Product
    {
        public string Name { get; set; }
        public Laptop(int id,string name):base(id)
        {
            this.Name = name;
            Console.WriteLine(Name);
        }
    }

}
