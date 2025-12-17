namespace StudentManagement.Models.Entities
{
    public class Student
    {
        public int StudentId { get; set; }     // Primary Key
        public string Name { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }
        public int MaxCredits { get; set; }

        // Navigation
        public ICollection<Enrollment> Enrollments { get; set; }
    }
}
