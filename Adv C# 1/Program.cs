using Adv_C__1.Classes;
using Adv_C__1.ClassesofGenerics;
using Adv_C__1.Constraints;
using System.ComponentModel;

namespace Adv_C__1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Q1: What is a generic class? Why use generics? 
            /*
             * generic class is a class defined with one or more type parameters (such as T) acting as placeholders for actual data types.
             * 
             * Using: 
             * 1-Type Safety: Errors are caught at compile time instead of runtime.
             * 2-Reusable code : One implementation works for many types.
             * 3-Better performance : No boxing and unboxing for value type.
             * 4- cleaner code: Avoids code duplication.
             */
            #endregion
            #region Question 2
            //Q2: Write a generic class Container<T> with Add and Get methods.
            var intContainer = new Container<int>();
            intContainer.Add(10);
            intContainer.Add(22);
            intContainer.Add(3);
            Console.WriteLine("IntContainer : " + intContainer.Get(1));

            var strContainer = new Container<string>();
            strContainer.Add("Ahmed");
            strContainer.Add("Ali");
            Console.WriteLine( "String Container : "+ strContainer.Get(0));
            Console.WriteLine();
            #endregion
            #region Question 3
            //Q3:What are multiple type parameters? Write Pair<TKey, TValue >.
            Console.WriteLine("Question 3");
            var pair1 = new Pair<int, string>(1, "mohamed");
            var pair2 = new Pair<double, string>(1.5, "Ali");
            Console.WriteLine(pair1);
            Console.WriteLine(pair2);
            Console.WriteLine();
            #endregion
            #region Question 4
            //Q4: What is a generic method? Write Swap<T> method. 
            /*
             * Generic Method : s a method declared with its own type parameters right after the method name .
             * 
             */
            Console.WriteLine("Question 4");
            int x= 5, y= 6;
            Utils.Swap(ref x, ref y);
            Console.WriteLine($"X = {x} , Y = {y}");
            Console.WriteLine();
            #endregion
            #region Question 5
            //Q5: Write a generic method FindMax<T> that finds maximum value
            Console.WriteLine("Question 5");
            Console.WriteLine(MathHelper.FindMax(10, 20));                    
            Console.WriteLine(MathHelper.FindMax("apple", "banana"));
            Console.WriteLine();
            #endregion
            #region Question 6
            //Q6: What is a generic interface? Write IRepository<T>.  
            /*
             * generic interface defines a type-independent contract with type parameters.
             */
            

            #endregion
            #region Question 7
            //Q7: What is the 'struct' constraint? Write an example. 
            /*
             * the struct constraint allow only value types and reference types are not allowed.
             */
            Console.WriteLine("Question 7");
            var intBox = new ValueBox<int>(43);
            var DoubleBox = new ValueBox<double>(12.90);
            Console.WriteLine("IntBox :  "+intBox.Value);
            Console.WriteLine("Double Box : "+DoubleBox.Value);
            Console.WriteLine();
            #endregion
            #region Question 8
            //Q8: What is the 'class' constraint? Write an example. 
            /*
             * the class constraint allows only reference types, value types are notallowed.
             * 
             */
            Console.WriteLine("Question 8");
            var strHlder = new ReferenceHolder<string>("Route");
            Console.WriteLine($"String Holder : {strHlder.Item}");
            Console.WriteLine();

            #endregion
            #region Question 9

            //Q9: What is the 'new()' constraint? Write an example.

            //the new() constraintrequires that the type has a public parameterless constructor.
            Console.WriteLine("Question 9");
            var factory = new Factory<Item>();
            Item newItem = factory.Create();
            Console.WriteLine(newItem.Id);
            Console.WriteLine();
            #endregion
            #region Question 10
            //Q10:  What is the interface constraint? Write an example. 
            // the interface constraint requires that the type implements the specified interface.
            Console.WriteLine("Question 10");
            var printer = new Printer<Document>();
            printer.PrintItem(new Document { Title = "title 1" });
            Console.WriteLine();
            #endregion
            #region Question 11
            //Q11: What is the base class constraint? Write an example. 

            //The BaseClassName constraint requires T to be either the specified base class itself or a class that inherits from it.
            Console.WriteLine("Question 11");
            var service = new EntityService<Order>();
            service.ShowId(new Order { Id = 234, Total = 400 });
            Console.WriteLine();
            #endregion
            #region Question 12
            //Q12: How do you apply multiple constraints? Write an example. 

            // you can combine multible constraints to futher restrict the types . (class, interface , new(),struct)
            Console.WriteLine("Question 12");
            var repo = new AuditRepository<AuditedOrder>();
            repo.CreateAndAudit(55);
            Console.WriteLine();

            #endregion
            #region Question 13
            //Q13: What does the 'default' keyword do in generics? 

            //Since the compiler doesn't know whether a type parameter T is a reference type or a value type eturns the default value for that type.

            #endregion
            #region Question 14
            //Q14: Write a SafeList<T> that returns default when the index is invalid.
            Console.WriteLine("Question 14");
            var nums = new SafeList<int>();
            nums.Add(10);
            Console.WriteLine(nums.Get(0));   
            Console.WriteLine(nums.Get(99));
            Console.WriteLine();
            #endregion
            #region Question 15
            //Q15: What is covariance? Explain the 'out' keyword. 
            /*
             * Covariance allows you to assign a generic type with a more derived type argument to a variable of 
             * the same generic type with a less derived (base) type argumentpreserving the inheritance direction.
             * out use : As return type 
             *          As property getter return type
             *          cannot be used as method parameter
             *          cannot be used in positions.
             */
            #endregion
            #region Question 16
            //Q16: What is contravariance? Explain the 'in' keyword. 

            /*
             * Contravariance allows you to assign a generic type with a less derived base type argument to a variable of the same generic type with a more derived type argument
             * reversing the inheritance direction
             *  USe in : As method parameter type
             *          As parameter of another method
             *          cannot be used as return type
             *          cannot be used in out positions.
             *  
             */
            #endregion
            #region Question 17
            //Q17: What is the difference between covariance and contravariance ?
            /*
             * Covariance and contravariance both allow flexible assignment between generic types based on inheritance, unlike ordinary generics without either keyword, which are invariant—meaning they allow T in both input and output positions and require an exact type match
             * cannot be assigned to,Both covariance and contravariance work only with interfaces and delegates and only with reference types, not value types like int.
             * covariance uses the out ,where contravariance uses the in keyword.
             * 
             */
            #endregion
            #region Question 18
            //Q18: How do static members work in generic types? 

            //In C#, each closed generic type is treated as a completely separate type at runtime.
            //Each closed generic type gets its own independent copy of static fields and properties.
            //A static constructor runs once per closed generic type, not once across all type arguments.
            #endregion
            #region Question 19
            //Q19: How can you inherit from a generic class? 
            /*
             * 1-closed Generic Inheritance: Specify a concrete type argument in the derived class.
             * 2-Open Generic Inheritance: Keep the derived class generic and forward the type parameters.
             * 
             */
            #endregion
            #region Question 20
            //Q20: Complete Exercise - Create a generic Cache<TKey, 
            //TValue > with Add, Get, Remove, Contains, and expiration support.

            #endregion

        }
    }
}
