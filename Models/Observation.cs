using System.ComponentModel.DataAnnotations;

namespace Zenith.Models
{
    public class Observation
    {
        public int ObservationId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Observation Date")]
        [DataType(DataType.Date)]
        public DateTime ObservationDate { get; set; }

        [Required]
        [Display(Name = "Observation Type")]
        public string ObservationType { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}