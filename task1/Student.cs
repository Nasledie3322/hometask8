
public class Student : Person
{
 int numCourses = 0;
     List<string> courses = new List<string>();
   List<int> grades = new List<int>();

    public Student(string name, string address) : base(name, address) { }

    public void AddCourseGrade(string course, int grade)
    {
        courses.Add(course);
        grades.Add(grade);
        numCourses++;
    }

    public void PrintGrades()
    {
        for (int i = 0; i < courses.Count; i++)
        {
            Console.WriteLine($"{courses[i]}: {grades[i]}");
        }
    }

    public double GetAverageGrade()
    {
        if (grades.Count == 0)
            return 0.0;

        int sum = 0;
        foreach (int grade in grades)
        {
            sum += grade;
        }
        return (double)sum / grades.Count;
    }

    public override string ToString()
    {
        return $"Student: {base.ToString()}";
    }
}
