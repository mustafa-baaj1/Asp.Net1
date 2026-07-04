using System;
using System.Collections.Generic;
using System.Linq;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.Services
{
    public class EmployeeManager
    {
        public List<Employee> Employees = new List<Employee>();

        public delegate void EmployeeAddedHandler(string message);
        public event EmployeeAddedHandler OnEmployeeAdded;

        public event Action<string> OnEmployeeDeleted;

        public void AddEmployee(Employee emp)
        {
            Employees.Add(emp);

            OnEmployeeAdded?.Invoke("Employee Added Successfully");
        }

        public void ViewEmployees()
        {
            if (Employees.Count == 0)
            {
                Console.WriteLine("No Employees Found");
                return;
            }

            foreach (var emp in Employees)
            {
                emp.DisplayInfo();
            }
        }

        public Employee SearchById(int id)
        {
            return Employees.FirstOrDefault(x => x.Id == id);
        }

        public void DeleteEmployee(int id)
        {
            var emp = SearchById(id);

            if (emp == null)
                throw new Exception("Employee Not Found");

            Employees.Remove(emp);

            OnEmployeeDeleted?.Invoke("Employee Deleted");
        }

        public void UpdateEmployee(int id, Employee newData)
        {
            var emp = SearchById(id);

            if (emp == null)
                throw new Exception("Employee Not Found");

            emp.FullName = newData.FullName;
            emp.Age = newData.Age;
            emp.Salary = newData.Salary;
            emp.Department = newData.Department;
        }

        public Dictionary<string, int> GetDepartmentStats()
        {
            return Employees
                .GroupBy(x => x.Department)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public Employee GetHighestSalaryEmployee()
        {
            return Employees.OrderByDescending(x => x.Salary).FirstOrDefault();
        }

        public double GetAverageSalary()
        {
            return Employees.Count == 0 ? 0 : Employees.Average(x => x.Salary);
        }

        public List<Employee> GetEmployeesByDepartment(string department)
        {
            return Employees.Where(x => x.Department == department).ToList();
        }

        public List<Employee> OrderBySalaryDesc()
        {
            return Employees.OrderByDescending(x => x.Salary).ToList();
        }
    }
}