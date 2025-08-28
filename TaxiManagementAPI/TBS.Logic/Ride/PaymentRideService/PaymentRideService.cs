using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class PaymentRideService : IPaymentRideService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        public PaymentRideService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<RideResponse> RidePayment()
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(customer => string.Equals(customer.UserName, username) && customer.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isPayStatusType = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Payment") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isPayStatusType);

                var isPendingStatus = await _unitOfWork.Statuses.Find(status => String.Equals(status.Name, "Pending") && status.StatusTypeId == isPayStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isPendingStatus);

                var isPayCompleteStatus = await _unitOfWork.Statuses.Find(status => String.Equals(status.Name, "Complete") && status.StatusTypeId == isPayStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isPayCompleteStatus);

                var isStatusType = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Ride") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusType);

                var isCancelStatus = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Cancel") && status.StatusTypeId == isStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isCancelStatus);

                var isReachedStatus = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Complete") && status.StatusTypeId == isStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isReachedStatus);

                var isRatingStatusType = await _unitOfWork.StatusTypes.Find(status => status.Name == "Rating" && status.IsDeleted == false);
                Assertion.IsNullOrNot(isRatingStatusType);

                var isRatingComplete = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Complete") && status.StatusTypeId == isRatingStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isRatingComplete);

               
                var ride = await _unitOfWork.Rides.Find(ride => ride.UserId == isCustomerExist.Id && ride.IsDeleted == false && ride.StatusId == isReachedStatus.Id);
                if (ride == null)
                    return new RideResponse("Ride not completed the whole process", ResponseResultEnum.Success);

                var payment = await _unitOfWork.Payments.Find(payment => payment.Id == ride.PaymentId && payment.IsDeleted == false);
                Assertion.IsNullOrNot(payment);

                var mode = await _unitOfWork.PaymentModes.Find(mode => mode.PaymentMode1 == "PrePaid" && mode.IsDeleted == false);
                Assertion.IsNullOrNot(mode);

                var isCurrentDriver = await _unitOfWork.UserDetails.Find(driver => driver.Id == ride.DriverId && driver.IsDeleted == false);
                Assertion.IsNullOrNot(isCurrentDriver);
                  
                if (payment.PayModeId != mode.Id && payment.StatusId== isPendingStatus.Id)
                {
                    if (isCurrentDriver.DueAmount == null)
                        isCurrentDriver.DueAmount = 0;

                    if (isCurrentDriver.Wallet == null)
                        isCurrentDriver.Wallet = 0;

                    isCustomerExist.DueAmount += payment.Amount;
                    isCurrentDriver.Wallet += payment.Amount;
                    payment.IsDeleted= true;
                    ride.IsDeleted = true;
                    _unitOfWork.SaveChanges();

                    return new RideResponse("Driver has decline your cash payment. Amount Added to due Amount Wallet", ResponseResultEnum.Success);
                }

                if(payment.PayModeId != mode.Id && payment.StatusId == isPayCompleteStatus.Id)
                {
                    if (isCurrentDriver.DueAmount == null)
                        isCurrentDriver.DueAmount = 0;

                    if (isCurrentDriver.Wallet == null)
                        isCurrentDriver.Wallet = 0;

                    isCurrentDriver.Wallet += payment.Amount;
                    payment.IsDeleted = true;
                    ride.IsDeleted = true;
                    _unitOfWork.SaveChanges();
                    return new RideResponse("Driver has Confirm your cash payment", ResponseResultEnum.Success);
                }

                if (isCustomerExist.DueAmount == null)
                    isCustomerExist.DueAmount = 0;

                if (isCustomerExist.Wallet == null)
                    isCustomerExist.Wallet = 0;

                isCustomerExist.Wallet -= (payment.Amount + isCustomerExist.DueAmount);
                isCustomerExist.DueAmount = 0;

                isCurrentDriver.Wallet += payment.Amount;

                ride.StatusId = isPayCompleteStatus.Id;
                ride.ModifyOn = DateTime.Now;
                ride.ModifyBy = username;
                ride.IsDeleted = true;

                payment.StatusId = isPayCompleteStatus.Id;
                payment.ModifyOn = DateTime.Now;
                payment.ModifyBy = username;
                payment.IsDeleted = true;
                _unitOfWork.SaveChanges();

                return new RideResponse("Payment Successfull. You can now book a new ride", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Success);
            }
        }

        public async Task<RideResponse> AddToWallet(AddMoneyRequest request)
        {
            try
            {
                var username = LoginUserName();

                var currentLoginUser = await _unitOfWork.UserDetails.Find(customer => customer.UserName == username);
                Assertion.IsNullOrNot(currentLoginUser);

                currentLoginUser.Wallet += request.Amount;
                _unitOfWork.SaveChanges();

                return new RideResponse("Money Added to Wallet", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> PayDueAmount()
        {
            try
            {
                var username = LoginUserName();
                var isCustomerExist = await _unitOfWork.UserDetails.Find(customer => customer.UserName == username);
                Assertion.IsNullOrNot(isCustomerExist);

                if (isCustomerExist.Wallet > isCustomerExist.DueAmount)
                {
                    isCustomerExist.Wallet -= isCustomerExist.DueAmount;
                    isCustomerExist.DueAmount = 0;
                    _unitOfWork.SaveChanges();
                    return new RideResponse("Your Due Amount is paid", ResponseResultEnum.Success);
                }

                return new RideResponse("Not enough money in wallet", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> UpdatePayment(int? id, PaymentUpdateRequest request)
        {
            try
            {
                var username = LoginUserName();

                var isPaymentIdExist = await _unitOfWork.Payments.Find(payment => payment.Id == id && payment.IsDeleted == false);
                Assertion.IsNullOrNot(isPaymentIdExist);

                isPaymentIdExist.Amount = request.Amount;
                isPaymentIdExist.ModifyOn = DateTime.Now;
                isPaymentIdExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new RideResponse("Payment Amount Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

    }
}