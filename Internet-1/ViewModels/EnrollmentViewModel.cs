namespace Internet_1.ViewModels
{
    public class EnrollmentViewModel
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public string StudentName { get; set; } = "";
        public string StudentEmail { get; set; } = "";
        public string CourseName { get; set; } = "";
        public string Category { get; set; } = "";
        public string Level { get; set; } = "";
        public string Duration { get; set; } = "";
        public string EnrollDate { get; set; } = "";
        public int Progress { get; set; }
    }
}
