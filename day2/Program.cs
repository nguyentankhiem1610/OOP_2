using System;
using System.Collections.Generic;
using System.Xml.Serialization;

public class Program
{
    private static void Main(string[] args)
    {
        Employee employee = new Employee();
        //employee.Id = "E123";
        //employee.Name = "John Doe";
        //employee.Age = 30;
        //employee.Coef = 1.5f;
        employee.DisplayInfo();
        Employee employee1 = new Employee("E456", "Jane Smith", 28, 1.2f);
        employee1.DisplayInfo();
        Employee employee2 = employee1;
        //Employee employee2 = new Employee(employee1);
        employee2.DisplayInfo();
        Console.ReadKey();
        //cho 2 lớp đối tượng lớp Point và Vector. Lớp Point có các 2 trường là tọa độ x y (float). Vector có 2 trường A B là 2 Point. 
        //1. Khai báo lớp Point. Bổ sung get set và 3 loại constructer cho từng trường
        //2. khai báo lớp vector. Bổ sung get set và 3 loại constructer cho từng trường
        //3. Bổ sung vào lớp Point phương thức tính khoảng cách giữa 2 điểm
        //4. Bổ sung vào lớp Point phương thức xác định vị trí của nó trong góc phần tư của hệ tọa độ decac 2 chiều
        //5. Bổ sung vào lớp Vector xác định tọa độ của vector
        //6. Bổ sung vào lớp Vector xác định góc cho 2 vector với nhau.
        //7.Trong hàm Main tạo 1 mảng gồm 5 Point tọa độ ngẫu nhiên . và kiểm tra kết quả từ câu 3 4 
        //8. lấy ngẫu nhiên 3 cặp điểm trong mảng trên để tạo thành 3 vector. sử dụng cấu trúc List để chứa 3 vector này. sau đó kiểm tra kết quả của câu 5 6 trong list đã nói tren

    }
}