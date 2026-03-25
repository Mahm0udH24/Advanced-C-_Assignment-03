using System;
using System.Collections.Generic;
using System.Linq;

namespace SchoolSystem.Services
{
    public class GradeService
    {
       
        public void PrintGrades(string title, IEnumerable<int> grades)
        {
            Console.WriteLine($"{title}: {string.Join(", ", grades)}");
        }

        public List<int> GetFailingGrades(List<int> grades)
        {
            return grades.Where(g => g < 75).ToList();
        }

        public void RemoveFailures(List<int> grades)
        {
            grades.RemoveAll(g => g < 75);
        }
    }
}