using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public interface IRideService
    {
        string RandomString();
        Task<int> SuitableDriver(Ride ride, VehicleRequest vehicleType);
        Task<int> DriverWithRating(Driver driver);
        double ToRadians(double angleIn10thofaDegree);
        decimal CalculateDistance(decimal lat1, decimal lat2, decimal lon1, decimal lon2);
        Task<decimal> Difference(Driver driver, Ride ride);
        Task<int> CalculateRidePayment(decimal distance);
    }
}