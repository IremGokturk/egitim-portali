namespace Internet_1.Models
{
    public class CourseEnrollment
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public string EnrollDate { get; set; } = "";
        public int Progress { get; set; }
        public AppUser? User { get; set; }
        public Course? Course { get; set; }
    }
}
