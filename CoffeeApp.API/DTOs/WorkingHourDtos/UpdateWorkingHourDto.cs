namespace CoffeeApp.API.DTOs.WorkingHourDtos
{
    public class UpdateWorkingHourDto
    {
        public int Id { get; set; }
        public string DayRange { get; set; }
        public TimeOnly OpenTime { get; set; }
        public TimeOnly CloseTime { get; set; }
    }
}
