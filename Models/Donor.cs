using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MousqeNeed.Models
{
    [Index(nameof(UserID), IsUnique = true)]
    public class Donor
    {
        [Key]
        public int DonorID { get; set; }

        [Required]
        [StringLength(35)]
        public string DEmail { get; set; }

        [Required]
        public string DFullName { get; set; }

        [Required]
        public string Dphone { get; set; }

        [ForeignKey(nameof(User))]
        public int UserID { get; set; }

        public User User { get; set; }
    }
}