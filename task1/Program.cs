
class Program
{
    static void Main()
    {
        Student student = new Student("Иван Иванов", "Москва");
        student.AddCourseGrade("Математика", 90);
        student.AddCourseGrade("Информатика", 85);

        Console.WriteLine(student);
        student.PrintGrades();
        Console.WriteLine($"Средний балл: {student.GetAverageGrade()}");

        Console.WriteLine();

        Teacher teacher = new Teacher("Сергей Петров", "Санкт-Петербург");
        teacher.AddCourse("Математика");
        teacher.AddCourse("Физика");
        teacher.AddCourse("Математика"); 
        Console.WriteLine(teacher);
        Console.WriteLine($"Удален курс Физика: {teacher.RemoveCourse("Физика")}");
        Console.WriteLine($"Удален курс Биология: {teacher.RemoveCourse("Биология")}");
    }
}
