
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MousqeNeed.Models
{
    public class Request
    {
        [Key]
        public int RequestID { get; set; }

        [Required]
        public DateTime RequestDate { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; }
        [Required]
        public string ImagePath { get; set; }

        [ForeignKey("MR_ID")]
        public int MosqueRepresentativeID { get; set; }

        public MosqueRepresentative MR_ID { get; set; }

        [ForeignKey("E_ID")]
        public int? EmployeeID { get; set; }

        public Employee? E_ID { get; set; }
    }
}
