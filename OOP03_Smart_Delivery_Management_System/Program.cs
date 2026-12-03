namespace OOP03_Smart_Delivery_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01_a
            /*
             *Method Overloading	                   *Method Overriding
             - Occurs within the same class.	        - Occurs between a base class and a derived class.
             - Methods have the same name	            - Methods have the same name and same parameters.
             - Used to provide multiple ways	        - Used to change or extend the behavior of an inherited method.
             - Inheritance	                            - Inheritance is required.
             - Resolved at compile time                 - Resolved at runtime
             - Does not require virtual or override.    - Requires virtual in the parent class and override in the child.
             */

            /*
              **SO**
               - Method Overloading is defining multiple methods with the same name but different parameters in the same class. It provides compile-time polymorphism.

               - Method Overriding is redefining an inherited method in a derived class using override. It provides runtime polymorphism.
            */
            #endregion

            #region Q01_b
            /*
             - Static Binding (Early Binding) occurs when the method to be called is determined at compile time, such as with method overloading.

             - Dynamic Binding (Late Binding) occurs when the method to be called is determined at runtime, such as with method overriding using virtual and override.
             */
            #endregion

            #region Q02_a
            /*
             The sealed keyword is used to prevent a class from being inherited by other classes. Once a class is declared as sealed, no class can derive from it. And it protects the implementation from being modified by derived classes.
             */
            #endregion

            #region Q02_b
            /*
             * Sealed Class
              - Prevents the entire class from being inherited.
              - Applied to a class.
              - No class can derive from it.

             * Sealed Method
              - Prevents a specific overridden method from being overridden again.
              - Applied to a method in a derived class.
              - The class can still be inherited, but the sealed method cannot be overridden further.
             */
            #endregion

            #region Q02_c
            /*
             - No, a sealed method cannot be overridden.
             - A method marked with the sealed keyword indicates that it is the final implementation of that method in the inheritance hierarchy. This prevents any further derived classes from changing its behavior.
             */
            #endregion
        }
    }
}
