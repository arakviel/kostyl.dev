// Вкладені namespace: зсередини видно зовнішні, навпаки — ні
using Academy.Courses;

Console.WriteLine(new Course().Describe());

namespace Academy
{
    class School
    {
        public static string Name = "Академія";
    }

    namespace Courses
    {
        class Course
        {
            public string Describe() => $"{School.Name}: курс C#";
        }
    }
}
