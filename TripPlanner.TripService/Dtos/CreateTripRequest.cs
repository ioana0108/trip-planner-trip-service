namespace TripPlanner.TripService.Dtos;

public class CreateTripRequest
{
    public string Title { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
}