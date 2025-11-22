namespace DemoApp1.Models
{
    public class Course
    {
        public int CourseId { get; set; }
       public string CourseName { get; set; }
        public int Coursecredits { get; set; }

        public List<Enrollment>? Enrollments { get; set; }
    }
}
