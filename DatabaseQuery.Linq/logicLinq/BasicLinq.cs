using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseQuery.Linq.logicLinq
{
    public class BasicLinq
    {
        public string Name { get; set; }
        public int Age { get; set; }


        public BasicLinq(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Information()
        {
            Console.WriteLine($"User name {Name} and the age of the use is {Age}");
        }


    }
}
