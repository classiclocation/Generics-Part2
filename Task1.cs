using System;
using System.Collections.Generic;

class Employee
{
    public string Name { get; set; }
    public string Position { get; set; }
    public double Salary { get; set; }
    public string Email { get; set; }

    public void Show()
    {
        Console.WriteLine(Name + " | " + Position + " | " +
                          Salary + " | " + Email);
    }
}

class Program
{
    static Employee ReadEmployee()
    {
        Employee employee = new Employee();

        Console.Write("Name: ");
        employee.Name = Console.ReadLine();

        Console.Write("Position: ");
        employee.Position = Console.ReadLine();

        Console.Write("Salary: ");
        employee.Salary = double.Parse(Console.ReadLine());

        Console.Write("Email: ");
        employee.Email = Console.ReadLine();

        return employee;
    }

    static void ShowAll(List<Employee> employees)
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("Empty");
            return;
        }

        for (int i = 0; i < employees.Count; i++)
        {
            Console.Write((i + 1) + ". ");
            employees[i].Show();
        }
    }

    static void Search(List<Employee> employees)
    {
        Console.WriteLine("1 Name | 2 Position | 3 Salary | 4 Email");
        Console.Write("Field: ");
        int field = int.Parse(Console.ReadLine());

        Console.Write("Value: ");
        string value = Console.ReadLine();
        bool found = false;

        for (int i = 0; i < employees.Count; i++)
        {
            Employee employee = employees[i];
            bool match = false;

            if (field == 1 && employee.Name.ToLower().Contains(value.ToLower()))
            {
                match = true;
            }
            else if (field == 2 && employee.Position.ToLower().Contains(value.ToLower()))
            {
                match = true;
            }
            else if (field == 3 && employee.Salary == double.Parse(value))
            {
                match = true;
            }
            else if (field == 4 && employee.Email.ToLower().Contains(value.ToLower()))
            {
                match = true;
            }

            if (match)
            {
                employee.Show();
                found = true;
            }
        }

        if (found == false)
        {
            Console.WriteLine("Not found");
        }
    }

    static void Sort(List<Employee> employees)
    {
        Console.WriteLine("1 Name | 2 Position | 3 Salary | 4 Email");
        Console.Write("Field: ");
        int field = int.Parse(Console.ReadLine());

        if (field == 1)
        {
            employees.Sort((a, b) => a.Name.CompareTo(b.Name));
        }
        else if (field == 2)
        {
            employees.Sort((a, b) => a.Position.CompareTo(b.Position));
        }
        else if (field == 3)
        {
            employees.Sort((a, b) => a.Salary.CompareTo(b.Salary));
        }
        else if (field == 4)
        {
            employees.Sort((a, b) => a.Email.CompareTo(b.Email));
        }

        Console.WriteLine("Sorted");
    }

    static void Main()
    {
        List<Employee> employees = new List<Employee>();
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine("\n1 Add | 2 Remove | 3 Edit | 4 Search");
            Console.WriteLine("5 Sort | 6 Show | 0 Exit");
            Console.Write("Choice: ");
            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                employees.Add(ReadEmployee());
            }
            else if (choice == 2)
            {
                ShowAll(employees);
                Console.Write("Number: ");
                int number = int.Parse(Console.ReadLine());

                if (number >= 1 && number <= employees.Count)
                {
                    employees.RemoveAt(number - 1);
                }
            }
            else if (choice == 3)
            {
                ShowAll(employees);
                Console.Write("Number: ");
                int number = int.Parse(Console.ReadLine());

                if (number >= 1 && number <= employees.Count)
                {
                    employees[number - 1] = ReadEmployee();
                }
            }
            else if (choice == 4)
            {
                Search(employees);
            }
            else if (choice == 5)
            {
                Sort(employees);
            }
            else if (choice == 6)
            {
                ShowAll(employees);
            }
        }
    }
}
