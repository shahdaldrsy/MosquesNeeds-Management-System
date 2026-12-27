using System.ComponentModel.DataAnnotations;

namespace MousqeNeed.Models
{
    public class Role
    {
        [Key]
        public int RoleID { get; set; }

        [Required]
        [StringLength(50)]
        public string RoleName { get; set; }

        [Required]
        [StringLength(50)]
        public string Description { get; set; }
    }
}