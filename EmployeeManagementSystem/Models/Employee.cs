using System;

namespace EmployeeManagementSystem.Models
{
    public class Employee : Person
    {
        public int Age { get; set; }
        public double Salary { get; set; }
        public string Department { get; set; }

        public Employee() { }

        public Employee(int id, string fullName, int age, double salary, string department)
            : base(id, fullName)
        {
            Age = age;
            Salary = salary;
            Department = department;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine(
                $"ID: {Id}, Name: {FullName}, Age: {Age}, Salary: {Salary}, Department: {Department}"
            );
        }
    }
}