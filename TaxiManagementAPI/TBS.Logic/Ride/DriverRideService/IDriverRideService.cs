using TBS.API;

namespace TBS.Logic
{
    public interface IDriverRideService
    {
        Task<RequestDetailResponse> GetRideRequest();
        Task<RideResponse> ConfirmRide(int RideToken);
        Task<RideResponse> UpdateRideStatusToInRide();
        Task<RideResponse> UpdateRideStatusToComplete();
        Task<RideResponse> ConfirmCashPayment(bool confirmPayment);
        Task<RideResponse> RatingByDriver(int RideId,RideRatingRequest request);
        Task<RideResponse> DeclineRide(int RideToken);
        Task<RideResponse> DriverUpdateLocation(LocationRequest request);
        Task<RideResponse> DriverUpdateAvailability(AvailabilityRequest request);
    }
}
