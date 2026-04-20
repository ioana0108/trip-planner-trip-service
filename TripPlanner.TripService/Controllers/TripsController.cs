using Microsoft.AspNetCore.Mvc;
using TripPlanner.TripService.Data;
using TripPlanner.TripService.Dtos;
using TripPlanner.TripService.Models;

namespace TripPlanner.TripService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TripsController : ControllerBase
{
    [HttpGet("test")]
    public IActionResult Test()
    {
        return Ok("Trip service works!");
    }

    [HttpPost]
    public IActionResult CreateTrip(CreateTripRequest request)
    {
        var trip = new Trip
        {
            Title = request.Title,
            Destination = request.Destination,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        FakeTripStore.Trips.Add(trip);

        return Ok(new
        {
            message = "Trip created successfully"
        });
    }

    [HttpGet]
    public IActionResult GetTrips()
    {
        return Ok(FakeTripStore.Trips);
    }
}