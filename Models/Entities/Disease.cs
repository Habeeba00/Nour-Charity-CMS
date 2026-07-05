using System.ComponentModel.DataAnnotations;

namespace CharitySystem.Models.Entities
{
    public class Disease
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public ICollection<BeneficiaryDisease> BeneficiaryDiseases { get; set; }
            = new List<BeneficiaryDisease>();
    }
}
