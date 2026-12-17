using System;
using System.Collections.Generic;
using System.Text;

namespace Lec1_AdvC__Solution
{
    internal class SafeList <T>
    {
        public static List<T> safeList = new(5);

        public static T Get(int index)
        {
            if (index < safeList.Capacity)
            {
                T value = safeList[0]; 
                Console.WriteLine("Index Valid");
                return value; // Just for example 
            }



          return default!;
        }
    }
}
