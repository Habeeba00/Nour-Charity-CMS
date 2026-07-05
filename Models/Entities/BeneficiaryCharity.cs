using System.ComponentModel.DataAnnotations.Schema;

namespace CharitySystem.Models.Entities.CharityManagementSystem.Models
{
    public class BeneficiaryCharity
    {
        public int Id { get; set; }

        public int BeneficiaryId { get; set; }

        public int CharityId { get; set; }

        public decimal MonthlyAmount { get; set; }

        [ForeignKey(nameof(BeneficiaryId))]
        public Beneficiary Beneficiary { get; set; } = null!;

        [ForeignKey(nameof(CharityId))]
        public Charity Charity { get; set; } = null!;
    }
}