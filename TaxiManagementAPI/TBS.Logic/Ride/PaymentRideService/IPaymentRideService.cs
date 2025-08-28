using TBS.API;

namespace TBS.Logic
{
    public interface IPaymentRideService
    {
        Task<RideResponse> RidePayment();
        Task<RideResponse> AddToWallet(AddMoneyRequest request);
        Task<RideResponse> UpdatePayment(int? id, PaymentUpdateRequest request);
        Task<RideResponse> PayDueAmount();
    }
}
