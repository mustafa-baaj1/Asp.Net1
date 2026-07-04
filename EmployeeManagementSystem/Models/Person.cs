using System;

namespace EmployeeManagementSystem.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public Person() { }

        public Person(int id, string fullName)
        {
            Id = id;
            FullName = fullName;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {Id}, Name: {FullName}");
        }
    }
}