namespace CoffeeApp.API.DTOs.WorkingHourDtos
{
    public class CreateWorkingHourDto
    {
        public string DayRange { get; set; }
        public TimeOnly OpenTime { get; set; }
        public TimeOnly CloseTime { get; set; }
    }
}
