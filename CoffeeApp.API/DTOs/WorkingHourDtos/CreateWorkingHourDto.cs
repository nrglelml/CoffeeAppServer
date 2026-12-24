using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.WorkingHourDtos
{
    public class CreateWorkingHourDto : IValidatableObject
    {
        [Required(ErrorMessage = "Gün aralığı zorunludur.")]
        [StringLength(100, ErrorMessage = "Gün aralığı en fazla 100 karakter olabilir.")]
        public string DayRange { get; set; }

        public TimeOnly OpenTime { get; set; }

        public TimeOnly CloseTime { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CloseTime <= OpenTime)
            {
                yield return new ValidationResult(
                    "Kapanış saati açılış saatinden sonra olmalı.",
                    new[] { nameof(CloseTime) });
            }
        }
    }
}
