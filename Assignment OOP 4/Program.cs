using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignment_OOP_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01 Part01

            // Static Binding happens at compile-time
            // compiler binds the method call based on the declared reference type.
            // Examples: Method Overloading, static methods

            // Dynamic Binding happens at runtime
            //The binding is deferred until runtime and is determined based on the actual object created in memory.
            // Examples: Method Overriding (Overriding virtual methods in inheritance).


            #endregion

            #region Question02 Part01

            // method overloading is same method name, different parameter lists within the same class. Resolved at compile time.

            // method overriding is Derived class overrides a virtual method from the base class using the override keyword. 



            #endregion

            #region Question03 Part01

            // virtual (Used in the Base Class)
            // Meaning: Declares that a method has a default implementation but can be overridden  in any derived class

            // override (Used in the Derived Class)
            // Meaning: Explicitly extends or modifies the implementation of an inherited virtua method

            // new (Used for Method Hiding)
            // Meaning: It is not used for overriding.Instead, it hides the base class method and breaks polymorphism.The method call will be resolved based on the Reference Type(Static Binding).


            #endregion

        }
    }
}
