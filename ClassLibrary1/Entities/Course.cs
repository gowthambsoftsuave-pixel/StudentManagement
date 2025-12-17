namespace StudentManagement.Models.Entities
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int Credits { get; set; }
        public int MaxStudents { get; set; }
        public string Department { get; set; }

        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
