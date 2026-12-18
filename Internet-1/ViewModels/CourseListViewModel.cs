namespace Internet_1.ViewModels
{
    public class CourseListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public string Level { get; set; } = "";
        public string Duration { get; set; } = "";
        public bool IsEnrolled { get; set; }
    }
}
