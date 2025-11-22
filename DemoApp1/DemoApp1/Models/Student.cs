using System.ComponentModel.DataAnnotations;

namespace DemoApp1.Models
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public int StudentNumber { get; set; }
        public List<Enrollment>? Enrollments { get; set; }
    }
}
