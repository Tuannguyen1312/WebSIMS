using System.ComponentModel.DataAnnotations;

namespace WebSMS.Models
{
    public class CourseViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Vote { get; set; }  // Giá trị từ 0–5
        public bool IsActive { get; set; }
    }
}
