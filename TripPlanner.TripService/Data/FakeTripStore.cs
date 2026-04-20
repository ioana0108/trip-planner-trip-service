using TripPlanner.TripService.Models;

namespace TripPlanner.TripService.Data;

public static class FakeTripStore
{
    public static List<Trip> Trips { get; } = new List<Trip>();
}