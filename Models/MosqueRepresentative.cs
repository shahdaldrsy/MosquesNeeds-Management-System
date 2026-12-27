
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MousqeNeed.Models
{
    [Index(nameof(MosqueID), IsUnique = true)]
    [Index(nameof(UserID), IsUnique = true)]
    public class MosqueRepresentative
    {
        [Key]
        public int MosqueRepresentativeID { get; set; }

        [Required]
        [StringLength(35)]
        public string MR_Email { get; set; }

        [Required]
        public string PassWordHash { get; set; }

        [Required]
        public string MRFullName { get; set; }

        [Required]
        public string MRphone { get; set; }

        // Foreign Key: Mosque
        [ForeignKey( nameof(Mosque))]
        public int MosqueID { get; set; }

        public Mosque Mosque { get; set; }

        // Foreign Key: User
        [ForeignKey(nameof(User))]
        public int UserID { get; set; }

        public User User { get; set; }
    }
}
