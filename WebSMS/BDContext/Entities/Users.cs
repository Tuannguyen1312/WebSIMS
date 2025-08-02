using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;

namespace WebSMS.BDContext.Entities
{
    public class Users
    {
        [Key]
        public int UserID { get; set; }

        [Column("Username", TypeName = "varchar(50)"), Required]
        public string Username { get; set; }

        [Column("PasswordHash", TypeName = "nvarchar(255)"), Required]

        public string PasswordHash { get; set; }

        [Column("Role", TypeName = "nvarchar(20)"), Required]

        public string Role { get; set; }   
        [AllowNull]
          
        public DateTime? CreatedAt { get; set; }
    }
}
