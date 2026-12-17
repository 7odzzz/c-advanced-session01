using Lec1_AdvC__Solution.BaseClass;

namespace Lec1_AdvC__Solution
{
    internal class Program
    {


        /*
        
   
        :/

        
        Q17: What is the difference between covariance and
        contravariance?

        Q18: How do static members work in generic types?

        Q19: How can you inherit from a generic class?

        Q20: Complete Exercise - Create a generic Cache<TKey,
        TValue>with Add, Get, Remove, Contains, and expiration support.
*/
        static void Main(string[] args)
        {
            #region 1.
            // We use generic class if we want to make things go dynamic by identifying the type when using the class
            // it's Good for reuseability , ensures type safety No {boxing,unboxing}
            #endregion

            #region 2.
            //Container<int> container = new Container<int>();
            //container.Add(1);
            //container.Add(2);
            //container.Add(3);
            //container.Get(2);

            #endregion

            #region 3.
            // Multiple parameters that a Class can have more than one generic <T,U,Z> everyone can be with diffrent Datatype   
            //Pair<string, int> pair01 = new();
            //Pair<float, double> pair02 = new();
            //Pair<decimal, bool> pair03 = new();
            #endregion

            #region 4.
            //Generic method is declared as Required to specifiy the type of parameter that should be passed
            //Container<int> container = new();
            //int x = 5, y = 9;
            //string name = "Doa", name2 = "hamasa";
            //container.Swap(x, y); // == container.Swap<int>(x, y)

            ////container.Swap(name, name2); // ensure type safety

            //Container<string> container01 = new();
            //container01.Swap(name, name2); ;

            #endregion

            #region 5.
            //int[] num = { 1, 2, 4, 2, 4, 44, 202 };
            //int max =Container<int>.MaxValue(num);
            //Console.WriteLine(max); // 202

            #endregion

            #region 6.
            // Generic INterface is to make the interface generic <T> which every class implement it could have it's own implementation  
                // Ex:
                    // if there exist method takes string in parameters here i forced anyone implements this interface must have this string parameter
                    // So we put generic to be more dynamic in use 
            IRepository<string> repository;
            #endregion

            #region 7.
            // Struct constraint it's a must any use of the Generic Class must be struct [Value Type]
            // internal struct MyStruct<T> where T : struct {general primary constraints} [0:1] only one constraint

            #endregion


            #region 8.
            // Class constraint is a must any use of the class to be a Class {Ref Type}
            // internal class MyClass <T> where T : class [lazem ay use yekon ref type class]
            #endregion


            #region 9.
            // new() => it's a must any usage of the class this class must have a parameter less ctor and if there exist user-defined one it still has error untill default ctor is initialized  
            // internal class MyClass <T> where T: new() {}
            #endregion


            #region 10.

            // interface Constr => any class that implement an interface must have the methods inside implemnted {IComparable ,INumber, IEnumable , etc...} [0,Manyy] Constr.

            //Pair.Check<Person>(); // Error because Person doesnt implement the IRepo IFace 
            //Pair.Check<Person>(); // Now it works after implementation is did in the person
            #endregion


            #region 11.
            // Base class Constraint => Special datatype {User-defined} a BaseClass that has many child inherits from it and it's a must to be a type of it

            //AnimalShelter<int> animal01 = new(); // Wrong
            //AnimalShelter<string> animal02 = new(); // Wrong

            // T must to be An animal {dog,cat} that inherits from base class
            // [0,1]
            // Special constraint {User-Defined}
            //AnimalShelter<Dog> animal01 = new AnimalShelter<Dog>(); 
            //AnimalShelter<Cat> animal02 = new AnimalShelter<Cat>();
            #endregion


            #region 12.
            // TO add multiple Constrains we must put it in order
            // pair class has an example of it 
            // internal Class MyClass <T> where T : class , IClonable,IComparable ,new() {}

            #endregion



            #region 13.

            // default keyword is just returning the default value of the received type doesnt throw exception
            // index lehad 5 
            // I called with index 9 {index out of range}
            // T return default assuming it's int type { 0 }

            #endregion



            #region 14.
            // returned default values if out of range 
            //SafeList<int>.safeList.Add(100);
            //SafeList<int>.safeList.Add(13);
            //SafeList<int>.safeList.Add(65);

            //int value01 = SafeList<int>.Get(9);
            //Console.WriteLine(value01);


            //SafeList<bool>.safeList.Add(true);
            //SafeList<bool>.safeList.Add(true);
            //SafeList<bool>.safeList.Add(false);

            //bool value02 = SafeList<bool>.Get(9);
            //Console.WriteLine(value02);


            #endregion



            #region 15.
            // Covariance is {producer} : animal produce dogs and cats with using out in <out T> 
            // only receives the output no input  
            // bymshy m3 el inheritance flow

            #endregion


            #region 16.
            // Contravariance is the opposite and used by <in T>  only received in an input not out put (T input) as param [Consumer] 
            // dogs , cats consume animal
            // mashya 3aks flow el inheritance
            // ref from dogs or cats holds object from animal

            #endregion



            #region 17.

            // Covariance is {producer} : animal produce dogs and cats with using out in <out T> 
            // only receives the output no input  
            // bymshy m3 el inheritance flow
            // animals Ref holds object of Cats ,Dogs 

            //------------------------------------------

            // Contravariance is [consumer] : the opposite and used by <in T>  only received in an input not out put (T input) as param [Consumer] 
            // dogs , cats consume animal
            // mashya 3aks flow el inheritance
            // ref from dogs or cats holds object from animal

            #endregion


            #region 18.
            // static works as diffrent copy for every called data type 
            // Pair<int> 3'er pair<string> 3'er pair<double>
            // kol wahed le nos5eto fel static

            Container<int> n1 = new();
            Container<int> n2 = new();
            Container<int> n3 = new();
            Container<int> n4 = new();

            Console.WriteLine(Container<int>.count); // 0
            n1.AddCount();
            n2.AddCount();
            n3.AddCount();
            n4.AddCount();
            Console.WriteLine(Container<int>.count); // 4
            
            
            
            Container<string> n5 = new();
            Container<string> n6 = new();
            Container<string> n7 = new();
            Container<string> n8 = new();

            Console.WriteLine(Container<string>.count); // 0
            n5.AddCount();
            n6.AddCount();
            n7.AddCount();
            n8.AddCount();
            Console.WriteLine(Container<string>.count); // 4

            #endregion

            #region 16.

            #endregion

        }
    }
}
