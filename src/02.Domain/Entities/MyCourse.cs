using System.ComponentModel.DataAnnotations;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class MyCourse:BaseEntity
    {
        public int UserId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
        public virtual User? User { get; set; }
        public virtual Course? Course { get; set; }
        public virtual Schedule? Schedule { get; set; }
    }
}
