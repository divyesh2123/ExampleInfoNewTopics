// See https://aka.ms/new-console-template for more information
using ExampleInfoNewTopics;
using System.Reflection;

Console.WriteLine("Hello, World!");

Employee emp = new Employee();

emp.Name = "weltec";
emp.Id = 1;
emp.Salary = 12;
emp.City = "vadodara";

Type type = emp.GetType();

var properties = type.GetProperties();


var p = SqlQueryGenerator.GenerateInsert<Employee>(emp);



Console.WriteLine(p.ToString());
