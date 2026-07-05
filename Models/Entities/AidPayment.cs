using CharitySystem.Models.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace CharitySystem.Models.Entities.CharityManagementSystem.Models
{
    public class AidPayment
    {
        
            public int Id { get; set; }

            public int BeneficiaryId { get; set; }

            public decimal Amount { get; set; }

            public DateTime PaymentDate { get; set; }

            public PaymentType PaymentType { get; set; }

            public string? Notes { get; set; }

            [ForeignKey(nameof(BeneficiaryId))]
            public Beneficiary Beneficiary { get; set; } = null!;
        
    }
}