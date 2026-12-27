
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MousqeNeed.Models
{
    [Index(nameof(UserID), IsUnique = true)]
    public class Employee
    {
        [Key]
        public int EmployeeID { get; set; }

        [Required]
        [StringLength(35)]
        public string E_Email { get; set; }

        [Required]
        public string EFullName { get; set; }

        [Required]
        public string Ephone { get; set; }

        [Required]
        public string JobTitle { get; set; }

        // الربط مع المستخدم
        [ForeignKey(nameof(User))]
        public int UserID { get; set; }

        public User User { get; set; }
    }
}
