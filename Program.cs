using System;
using SchoolSystem.Models;
using SchoolSystem.Services;

class Program
{
    // Question 1
    static void Main()
    {
      
        Student student1 = new Student("Ahmed");
        student1.Grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

        GradeService service = new GradeService();

     
        service.PrintGrades("original grades", student1.Grades);

        student1.Grades.Sort();
        service.PrintGrades("sorted grades", student1.Grades);

        var fails = service.GetFailingGrades(student1.Grades);
        service.PrintGrades("failing grades", fails);

        service.RemoveFailures(student1.Grades);
        service.PrintGrades("Final Grades", student1.Grades);
    }
}