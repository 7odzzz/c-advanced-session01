using System;
using System.Collections.Generic;
using System.Text;

namespace Lec1_AdvC__Solution
{
    internal class Pair /*<TKey,TValue> */ /*<T> where T : class , ICloneable , IComparable , new()*/
    {
            public static void Check<T> () where T: IRepository<T>
            {
                Console.WriteLine("Hello From Pair Class");

            }
    }
}
