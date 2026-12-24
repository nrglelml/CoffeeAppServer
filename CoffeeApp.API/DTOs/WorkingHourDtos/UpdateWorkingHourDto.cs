using System.ComponentModel.DataAnnotations;

namespace CoffeeApp.API.DTOs.WorkingHourDtos
{
    public class UpdateWorkingHourDto : IValidatableObject
    {
        public int Id { get; set; }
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
