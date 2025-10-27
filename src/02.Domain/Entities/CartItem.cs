using System.ComponentModel.DataAnnotations.Schema;
using MyApp.Base;

namespace MyApp.Domain.Entities
{
    public class CartItem : BaseEntity
    {
        public int CartId { get; set; }
        public int CourseId { get; set; }
        public int ScheduleId { get; set; }
        public virtual Cart? Cart { get; set; }
        public virtual Course? Course { get; set; }
        public virtual Schedule? Schedule { get; set; }
    }
}
