using FlightCompensationApp.Models;

namespace FlightCompensationApp.Data
{
    public static class DataSeeder
    {
        public static void SeedFlights(ApplicationDbContext context)
        {

            context.Claims.RemoveRange(context.Claims);
            context.SaveChanges();

            context.Flights.RemoveRange(context.Flights);
            context.SaveChanges();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "DataSeed", "flights_small.csv");

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines.Skip(1)) // skip header
            {
                var parts = line.Split(',', StringSplitOptions.TrimEntries);

                var flight = new Flight
                {
                    FlightNumber = parts[0],
                    FlightDate = DateTime.Parse(parts[1]),
                    DelayMinutes = int.TryParse(parts[2], out var delay) ? delay : 0,
                    DistanceKm = int.TryParse(parts[5], out var dist) ? dist : 1000,
                    IsCancelled = false
                };

                context.Flights.Add(flight);
            }

            context.SaveChanges();
        }
    }
}