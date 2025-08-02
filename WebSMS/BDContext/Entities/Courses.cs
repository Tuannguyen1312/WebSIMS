using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace WebSMS.BDContext.Entities
{
    public class Courses
    {
        [Key]
        public int CourseID { get; set; }

        [Column("CourseCode",TypeName = "varchar(20)"), Required]
        public string CourseCode { get; set; }

        [Column("CourseName", TypeName = "varchar(100)"), Required]

        public string CourseName { get; set; }

        [Column("Description", TypeName = "varchar(200)"), AllowNull]
        public string Description { get; set; }
        [Column("Credits", TypeName = "integer")]
        public int Credits { get; set; }

        [Column("Department", TypeName = "varchar(100)"),AllowNull]
        public string Department { get; set; }

        [AllowNull]

        public DateTime? CreatedAt { get; set; }


    }
}
