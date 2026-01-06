using System;

namespace InterfaceExample
{
    // The Employee class inherits from the IQuittable interface,
    // which means it MUST implement the Quit() method.
    public class Employee : IQuittable
    {
        // Employee properties to hold data for each employee object.
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Constructor to easily create an Employee with a first and last name.
        public Employee(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        // Implementation of the Quit() method from the IQuittable interface.
        // This method will print a message when the employee "quits".
        public void Quit()
        {
            Console.WriteLine($"{FirstName} {LastName} has quit the company. 😢");
        }
    }
}
