using System;
using System.Collections.Generic;
using System.Text;

namespace Lec1_AdvC__Solution
{
    internal class Person : IRepository<Person>
    {
        public void Add()
        {
            Console.WriteLine("Implemented successfully");
        }
    }
}
