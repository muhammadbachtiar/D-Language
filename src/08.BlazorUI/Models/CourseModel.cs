public class CourseModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public int CategoryId { get; set; }
        public virtual CategoryModel? Category { get; set; }
        public string? Description { get; set; }
        public string? Thumbnail { get; set; }
        public decimal Price { get; set; }
        public List<string> Schedule { get; set; } = new();
    }
