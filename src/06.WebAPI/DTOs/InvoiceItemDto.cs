namespace MyApp.WebAPI.DTOs
{
    public sealed class InvoiceItemDto
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string? CourseTitle { get; set; }
        public string? CategoryTitle { get; set; }
        public DateTimeOffset ScheduleAt { get; set; }
        public decimal CoursePrice { get; set; }
    }

    public sealed class CreateInvoiceItemDto
    {
        public int InvoiceId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
    }

}