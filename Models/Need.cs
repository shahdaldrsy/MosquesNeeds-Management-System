
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MousqeNeed.Models
{
    public class Need
    {
        [Key]
        public int NeedID { get; set; }

        [Required]
        [StringLength(60)]
        public string Description { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal RequiredAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SuppliedAmount { get; set; }

        [ForeignKey("R_ID")]
        public int RequestID { get; set; }

        public Request R_ID { get; set; }
    }
}
