using TBS.API;

namespace TBS.Logic
{
    public interface ICustomerRideService
    {
        Task<RideResponse> BookRide(RideRequest request);
        Task<RideDetailResponse> RideDetail();
        Task<RideStatusResponse> RideStatus();
        Task<RideResponse> CancelRide(int RideId,CancellationRequest request);
        Task<RideResponse> RatingByUser(int RideId, RideRatingRequest request);
        Task<RideHistoryResponse> RideHistory();
    }
}
