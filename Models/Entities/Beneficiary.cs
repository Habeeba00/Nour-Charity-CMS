using CharitySystem.Models.Entities.CharityManagementSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace CharitySystem.Models.Entities
{
    public class Beneficiary
    {
       
            public int Id { get; set; }

            [Required]
            [MaxLength(100)]
            public string FullName { get; set; }

            [Required]
            [StringLength(14)]
            public string NationalId { get; set; }

            [Phone]
            public string? Phone { get; set; }

            [MaxLength(250)]
            public string? Address { get; set; }

            [Range(0, double.MaxValue)]
            public decimal FamilyIncome { get; set; }

            [Range(0, double.MaxValue)]
            public decimal GovernmentPension { get; set; }

            [Range(0, double.MaxValue)]
            public decimal MonthlyExpenses { get; set; }

            public decimal RemainingAmount { get; set; }

            public decimal SuggestedAid { get; set; }

            public string? DocumentsPath { get; set; }

            public string? Notes { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.Now;

            public ICollection<Dependent> Dependents { get; set; } = new List<Dependent>();

            public ICollection<BeneficiaryDisease> BeneficiaryDiseases { get; set; } = new List<BeneficiaryDisease>();

            public ICollection<BeneficiaryCharity> BeneficiaryCharities { get; set; } = new List<BeneficiaryCharity>();

            public ICollection<AidPayment> AidPayments { get; set; } = new List<AidPayment>();
        }
    }


