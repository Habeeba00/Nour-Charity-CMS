using CharitySystem.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CharitySystem.Models.Entities
{
    public class Dependent
    {
        public int Id { get; set; }

        [Required]
        public int BeneficiaryId { get; set; }

        [ForeignKey(nameof(BeneficiaryId))]
        public Beneficiary Beneficiary { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public Relationship Relationship { get; set; } = Relationship.Other;

        public JobStatus JobStatus { get; set; }

        public EducationalStage EducationalStage { get; set; }

        public decimal MonthlyIncome { get; set; }
    }
}
