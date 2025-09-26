
public class Teacher : Person
{
int numCourses = 0;
   List<string> courses = new List<string>();

    public Teacher(string name, string address) : base(name, address) { }

    public bool AddCourse(string course)
    {
        if (courses.Contains(course))
            return false;

        courses.Add(course);
        numCourses++;
        return true;
    }

    public bool RemoveCourse(string course)
    {
        if (!courses.Contains(course))
            return false;

        courses.Remove(course);
        numCourses--;
        return true;
    }

    public override string ToString()
    {
        return $"Teacher: {base.ToString()}";
    }
}
