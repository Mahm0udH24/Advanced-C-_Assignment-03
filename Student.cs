namespace SchoolSystem.Models
{
    public class Student
    {
        public string Name { get; set; }
        public List<int> Grades { get; set; } = new List<int>();

        public Student(string name)
        {
            Name = name;
        }
    }
}