
using System.ComponentModel.DataAnnotations;

namespace MousqeNeed.Models
{
    public class Mosque
    {
        [Key]
        public int MosqueID { get; set; }

        [Required]
        [StringLength(35)]
        public string Address { get; set; }

        [Required]
        [StringLength(35)]
        public string MosqueName { get; set; }

        public MosqueRepresentative MosqueRepresentative { get; set; }
    }
}
