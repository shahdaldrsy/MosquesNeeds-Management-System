
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MousqeNeed.Models
{
    public class Contribution
    {
        [Key]
        public int ContributionID { get; set; }

        [Required]
        public DateTime ContributionDate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        // Donor
        [ForeignKey("D_ID")]
        public int DonorID { get; set; }

        public Donor D_ID { get; set; }

        // Need
        [ForeignKey("N_ID")]
        public int NeedID { get; set; }

        public Need N_ID { get; set; }
    }
}
