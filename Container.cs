using System;
using System.Collections.Generic;
using System.Text;

namespace Lec1_AdvC__Solution
{
    internal class Container<T>
    {
        List<T> list = new();

        public static int count = 0;

        public  void AddCount() => count++;

        public void Add(T item) => list.Add(item);

        public void Get(int index)
        {
            Console.WriteLine($" List: {list[index]}");
        }

        public void Swap<T> (T x , T y)
        {
            T temp = x;
            x = y;
            y = temp;
            Console.WriteLine($"X:{x} Y:{y} ");
        }

         public static T MaxValue<T> (T[] items) where T : IComparable<T>
        {
            T max = items[0];

            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].CompareTo(max) > 0)
                    max = items[i];



            }
            return max;

        }
    }
}
