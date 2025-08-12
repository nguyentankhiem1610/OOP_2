using System;
namespace day2;
public class Program
{
    public static void Main(string[] args)
    {
        Employee employee = new Employee
        {
            Id = 1,
            Name = "John Doe",
            Age = 30,
            Coef = "A"
        };
        Console.WriteLine($"Id: {employee.Id}, Name: {employee.Name}, Age: {employee.Age}, Coef: {employee.Coef}");
        Console.ReadKey();
    }
}