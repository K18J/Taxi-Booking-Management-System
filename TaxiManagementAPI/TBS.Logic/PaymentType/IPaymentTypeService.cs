using TBS.API;

namespace TBS.Logic
{
    public interface IPaymentTypeService
    {
        Task<PaymentResponse> Add(PaymentModeRequest request);
        Task<PaymentResponse> Delete(int? id);
        Task<PaymentResponse> Update(int? id, PaymentModeRequest request);
        Task<PaymentModeListResponse> PaymentModes();
    }
}