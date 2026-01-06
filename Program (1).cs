using System;

namespace PolymorphismDemo
{
    // The IQuittable interface defines a contract that includes a Quit() method.
    // Any class that implements this interface must define how Quit() behaves.
    interface IQuittable
    {
        void Quit();
    }

    // The Employee class represents a basic employee object.
    // It implements the IQuittable interface, meaning it must include the Quit() method.
    class Employee : IQuittable
    {
        // Properties for storing employee information.
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Implementing the Quit() method from the IQuittable interface.
        // This method prints a message indicating the employee has quit.
        public void Quit()
        {
            Console.WriteLine($"{FirstName} {LastName} (ID: {Id}) has quit their job. Goodbye!");
        }
    }

    // The Program class contains the Main() method — the entry point of the console app.
    class Program
    {
        static void Main(string[] args)
        {
            // Create a new instance of Employee and assign values to its properties.
            Employee employee1 = new Employee
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe"
            };

            // Use polymorphism by creating an object of type IQuittable,
            // but instantiate it as an Employee.
            // This works because Employee implements IQuittable.
            IQuittable quittableEmployee = employee1;

            // Call the Quit() method through the IQuittable interface reference.
            // Even though the variable type is IQuittable, it will execute the Employee version of Quit().
            quittableEmployee.Quit();

            // Wait for the user to press a key before closing the console window.
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
