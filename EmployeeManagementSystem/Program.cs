using System;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Services;

namespace EmployeeManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeManager manager = new EmployeeManager();

            manager.OnEmployeeAdded += msg => Console.WriteLine(msg);

            manager.OnEmployeeDeleted += msg => Console.WriteLine(msg);

            while (true)
            {
                Console.WriteLine("\n========= EMPLOYEE SYSTEM =========");
                Console.WriteLine("1- Add Employee");
                Console.WriteLine("2- View Employees");
                Console.WriteLine("3- Search Employee");
                Console.WriteLine("4- Update Employee");
                Console.WriteLine("5- Delete Employee");
                Console.WriteLine("6- Department Statistics");
                Console.WriteLine("7- Salary Statistics");
                Console.WriteLine("8- Exit");
                Console.Write("Choose option: ");

                int choice;

                try
                {
                    choice = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            Console.Write("Id: ");
                            int id = int.Parse(Console.ReadLine());

                            Console.Write("Full Name: ");
                            string name = Console.ReadLine();

                            Console.Write("Age: ");
                            int age = int.Parse(Console.ReadLine());

                            Console.Write("Salary: ");
                            double salary = double.Parse(Console.ReadLine());

                            Console.Write("Department: ");
                            string dept = Console.ReadLine();

                            manager.AddEmployee(new Employee(id, name, age, salary, dept));
                            break;

                        case 2:
                            manager.ViewEmployees();
                            break;

                        case 3:
                            Console.Write("Enter Id: ");
                            var emp = manager.SearchById(int.Parse(Console.ReadLine()));

                            if (emp == null)
                                Console.WriteLine("Employee Not Found");
                            else
                                emp.DisplayInfo();
                            break;

                        case 4:
                            Console.Write("Enter Id: ");
                            int uid = int.Parse(Console.ReadLine());

                            Console.Write("New Name: ");
                            string n = Console.ReadLine();

                            Console.Write("New Age: ");
                            int a = int.Parse(Console.ReadLine());

                            Console.Write("New Salary: ");
                            double s = double.Parse(Console.ReadLine());

                            Console.Write("New Department: ");
                            string d = Console.ReadLine();

                            manager.UpdateEmployee(uid, new Employee(uid, n, a, s, d));
                            Console.WriteLine("Employee Updated Successfully");
                            break;

                        case 5:
                            Console.Write("Enter Id: ");
                            manager.DeleteEmployee(int.Parse(Console.ReadLine()));
                            break;

                        case 6:
                            Console.WriteLine("\n--- Department Statistics ---");
                            var stats = manager.GetDepartmentStats();

                            foreach (var item in stats)
                                Console.WriteLine($"{item.Key} -> {item.Value}");
                            break;

                        case 7:
                            Console.WriteLine("\n--- Salary Statistics ---");

                            var highest = manager.GetHighestSalaryEmployee();
                            if (highest != null)
                                Console.WriteLine("Highest Salary: " + highest.FullName);

                            Console.WriteLine("Average Salary: " + manager.GetAverageSalary());
                            break;

                        case 8:
                            return;

                        default:
                            Console.WriteLine("Invalid option!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}