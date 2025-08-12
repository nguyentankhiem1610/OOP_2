using System;

public class Employee
{

    private string id;
    //public string getId()
    //{
    //    return id;
    //}
    //public void setId(string id)
    //{
    //    this.id = id;
    //}
    //public string Id { get; set; }
    public string Id { get => id; set => id = value; }

    private string name;
    public string Name { get => name; set => name = value; }
    //public string Name { get; set; }
    private int age;
    public int Age { get => age; set => age = value; }
    private float coef;
    public float Coef { get => coef; set => coef = value; }
    private Department department;

    public Employee()
    {
        id = "Unknown";
        name = "Unknown";
        age = 0;
        coef = 0.0f;
    }
    public void DisplayInfo()
    {
        Console.WriteLine($"Employee: {id}, {name}, {age}, {coef}");
    }
    public Employee(string id1, string name1, int age1, float coef1)
    {
        id = id1;
        name = name1;
        age = age1;
        coef = coef1;
    }
    public Employee(Employee employee)
    {
        id = employee.id;
        name = employee.name;
        age = employee.age;
        coef = employee.coef;
        department = new Department(employee.department);
    }
}
