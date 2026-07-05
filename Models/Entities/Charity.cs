using System.ComponentModel.DataAnnotations;

namespace CharitySystem.Models.Entities.CharityManagementSystem.Models
{
    public class Charity
    {

        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public ICollection<BeneficiaryCharity> BeneficiaryCharities { get; set; }
            = new List<BeneficiaryCharity>();

    }
}