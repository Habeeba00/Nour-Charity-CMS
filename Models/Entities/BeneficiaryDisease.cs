using System.ComponentModel.DataAnnotations.Schema;

namespace CharitySystem.Models.Entities
{
    public class BeneficiaryDisease
    {
        public int Id { get; set; }

        public int BeneficiaryId { get; set; }

        public int DiseaseId { get; set; }

        [ForeignKey(nameof(BeneficiaryId))]
        public Beneficiary Beneficiary { get; set; } = null!;

        [ForeignKey(nameof(DiseaseId))]
        public Disease Disease { get; set; } = null!;
    }
}