using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class PaymentTypeService : IPaymentTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        public PaymentTypeService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<PaymentResponse> Add(PaymentModeRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (request.PaymentModeType == null || request.PaymentModeType == "")
                    return new PaymentResponse("Payment Mode Type Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isPaymentModeTypeExist = await _unitOfWork.PaymentModes.Find(type => string.Equals(type.PaymentMode1, request.PaymentModeType) && type.IsDeleted == false);

                if (isPaymentModeTypeExist != null)
                    return new PaymentResponse("Payment Mode Type Already Exist", ResponseResultEnum.Warning);

                var newPaymentModeType = new PaymentMode
                {
                    PaymentMode1 = request.PaymentModeType,
                    CreatedBy = null,
                    CreatedOn = DateTime.Now,
                    ModifyBy = username,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.PaymentModes.Add(newPaymentModeType);
                _unitOfWork.SaveChanges();

                return new PaymentResponse("Payment Mode Type Added", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new PaymentResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<PaymentResponse> Delete(int? id)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new PaymentResponse("Id Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isPaymentTypeExist = await _unitOfWork.PaymentModes.Find(type => type.Id == id);

                if (isPaymentTypeExist == null)
                    return new PaymentResponse("Payment Mode Type Does Not Exist", ResponseResultEnum.Warning);

                isPaymentTypeExist.IsDeleted = true;
                isPaymentTypeExist.ModifyOn = DateTime.Now;
                isPaymentTypeExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new PaymentResponse("Payment Mode Type Deleted", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new PaymentResponse("AreaName Cannot be Null or Empty", ResponseResultEnum.Warning);
            }
        }

        public async Task<PaymentModeListResponse> PaymentModes()
        {
            try
            {
                var paymentModes = await _unitOfWork.PaymentModes.FindList(paymentType => paymentType.IsDeleted == false);
                var paymentModesList = new List<string>();
                foreach (var mode in paymentModes)
                {
                    if (mode.PaymentMode1 != null)
                        paymentModesList.Add(mode.PaymentMode1);
                }
                if (paymentModesList == null)
                    return new PaymentModeListResponse("No Payment Mode", ResponseResultEnum.Warning);

                return new PaymentModeListResponse(paymentModesList, "Payment Mode List", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new PaymentModeListResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<PaymentResponse> Update(int? id, PaymentModeRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new PaymentResponse("Id Cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.PaymentModeType == null || request.PaymentModeType == "")
                    return new PaymentResponse("Payment Mode Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isPaymentModeTypeTypeExist = await _unitOfWork.PaymentModes.Find(type => string.Equals(type.PaymentMode1, request.PaymentModeType) && type.IsDeleted == false);

                if (isPaymentModeTypeTypeExist == null)
                    return new PaymentResponse("Payment Mode Does Not Exist", ResponseResultEnum.Warning);

                isPaymentModeTypeTypeExist.PaymentMode1 = request.PaymentModeType;
                isPaymentModeTypeTypeExist.ModifyOn = DateTime.Now;
                isPaymentModeTypeTypeExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new PaymentResponse("Payment Mode Name Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new PaymentResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}