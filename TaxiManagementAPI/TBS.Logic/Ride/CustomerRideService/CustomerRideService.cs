using Microsoft.AspNetCore.Http;
using System.ComponentModel;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class CustomerRideService : ICustomerRideService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILocationService _locationService;
        private readonly IRideService _rideService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
           return  _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public CustomerRideService(IUnitOfWork unitOfWork, ILocationService locationService, IHttpContextAccessor httpContextAccessor, IRideService rideService)
        {
            _unitOfWork = unitOfWork;
            _locationService = locationService;
            _httpContextAccessor = httpContextAccessor;
            _rideService = rideService;
        }

        private async Task<bool> CheckCustomerWallet(int amount)
        {
            var username = LoginUserName();
            var isCustomeExist = await _unitOfWork.UserDetails.Find(customer=>customer.UserName== username && customer.Wallet>=amount && customer.DueAmount<100);
            if(isCustomeExist == null)
                return false;
            return true;
        }


        public async Task<RideResponse> BookRide(RideRequest request)
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(type => string.Equals(type.UserName, username) && type.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(s => s.Name == "Ride" && s.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRide);

                var isStatusTypePayment = await _unitOfWork.StatusTypes.Find(s => s.Name == "Payment" && s.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypePayment);

                var isStatusTypeRating = await _unitOfWork.StatusTypes.Find(s => s.Name == "Rating" && s.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRating);

                var isRequestStatus = await _unitOfWork.Statuses
                                     .Find(type => string.Equals(type.Name, "Request") && type.IsDeleted == false && type.StatusTypeId == isStatusTypeRide.Id);
                Assertion.IsNullOrNot(isRequestStatus);

                var isWaitingStatus = await _unitOfWork.Statuses
                                     .Find(type => string.Equals(type.Name, "Waiting") && type.IsDeleted == false && type.StatusTypeId == isStatusTypeRide.Id);
                Assertion.IsNullOrNot(isWaitingStatus);

                var isUnAvailableStatus = await _unitOfWork.Statuses
                                     .Find(type => string.Equals(type.Name, "UnAvailable") && type.IsDeleted == false && type.StatusTypeId == isStatusTypeRide.Id);
                Assertion.IsNullOrNot(isUnAvailableStatus);

                var isPaymentPendingStatus = await _unitOfWork.Statuses
                                            .Find(type => string.Equals(type.Name, "Pending") && type.IsDeleted == false && type.StatusTypeId == isStatusTypePayment.Id);
                Assertion.IsNullOrNot(isPaymentPendingStatus);

                var isPaymentModeExist = await _unitOfWork.PaymentModes
                                      .Find(type => string.Equals(type.PaymentMode1, request.RidePaymentMode) && type.IsDeleted == false);
                Assertion.IsNullOrNot(isPaymentModeExist);

                var isVehicleTypeExist = await _unitOfWork.Vehicles
                                     .IsExist(type => string.Equals(type.VehicleType, request.VehicleType) && type.IsDeleted == false);
                if (!isVehicleTypeExist)
                    return new RideResponse("Vehicle Type Does not Exist", ResponseResultEnum.Warning);

                bool isRideCompleted = await _unitOfWork.Rides
                                             .IsExist(ride => ride.UserId == isCustomerExist.Id && ride.IsDeleted == false);
                if (isRideCompleted)
                    return new RideResponse("Customer Didnt completed whole proces", ResponseResultEnum.Warning);


                var isPickUpAreaExist = await _unitOfWork.Areas
                                       .Find(type => string.Equals(type.Name, request.PickUpArea) && type.IsDeleted == false);
                Assertion.IsNullOrNot(isPickUpAreaExist);

                string pickupAddress = request.PickUpArea + "," + request.PickUpCity + "," + request.PickUpState;

                var pickUp = _locationService.GetLatLngAsync(pickupAddress);

                var pickUpLocation = new Location()
                {
                    Street = request.PickUpStreet,
                    AreaId = isPickUpAreaExist.Id,
                    Longitude = (decimal)pickUp.Result.Longitude,
                    Latitude = (decimal)pickUp.Result.Latitude,
                    CreatedBy = isCustomerExist.UserName,
                    ModifyBy = null,
                    CreatedOn = DateTime.Now,
                    ModifyOn = null,
                };
                _unitOfWork.Locations.Add(pickUpLocation);
                _unitOfWork.SaveChanges();
           
                var isDestinationAreaExist = await _unitOfWork.Areas
                                             .Find(type => string.Equals(type.Name, request.DestinationArea) && type.IsDeleted == false);
                Assertion.IsNullOrNot(isDestinationAreaExist);


                string droppOffAddress = request.DestinationArea + "," + request.DestinationCity + "," + request.DestinationState;

                var dropUp = _locationService.GetLatLngAsync(droppOffAddress);

                var DestinationLocation = new Location()
                {
                    Street = request.DestinationStreet,
                    AreaId = isDestinationAreaExist.Id,
                    Longitude = (decimal)dropUp.Result.Longitude,
                    Latitude = (decimal)dropUp.Result.Latitude,
                    CreatedBy = isCustomerExist.UserName,
                    ModifyBy = null,
                    CreatedOn = DateTime.Now,
                    ModifyOn = null,
                };
                _unitOfWork.Locations.Add(DestinationLocation);
                _unitOfWork.SaveChanges();
              
                var distance = _rideService.CalculateDistance(pickUpLocation.Latitude, DestinationLocation.Latitude, pickUpLocation.Longitude, DestinationLocation.Longitude);
                bool checkCustomerWallet = await CheckCustomerWallet(await _rideService.CalculateRidePayment(distance));
                if(!checkCustomerWallet)
                    return new RideResponse("You must have atleast 1000 in your walllet or your due amount should not be greater than 100", ResponseResultEnum.Warning);

                bool isPaymentTokenExist = true;
                string paymentToken = "";
                while (isPaymentTokenExist)
                {
                    paymentToken = _rideService.RandomString().ToLower();
                    isPaymentTokenExist = await _unitOfWork.Payments.IsExist(payment => payment.TransactionToken == paymentToken);
                }
               
                var newRidePayment = new Payment
                {
                    TransactionToken = paymentToken,
                    PayModeId = isPaymentModeExist.Id,
                    StatusId = isPaymentPendingStatus.Id,
                    TransactionTimeStamp = null,
                    Amount = await _rideService.CalculateRidePayment(distance),
                    CreatedBy = isCustomerExist.UserName,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.Payments.Add(newRidePayment);
                _unitOfWork.SaveChanges();
      
                bool isRideTokenExist = true;
                string rideToken = "";
                while (isRideTokenExist)
                {
                    rideToken = _rideService.RandomString().ToLower();
                    isRideTokenExist = await _unitOfWork.Rides.IsExist(ride => ride.RideToken == rideToken);
                }

                var newRide = new Ride()
                {
                    RideToken = rideToken,
                    PaymentId = newRidePayment.Id,
                    UserId = isCustomerExist.Id,
                    DriverId = null,
                    StatusId = isRequestStatus.Id,
                    PickUpId = pickUpLocation.Id,
                    DestinationId = DestinationLocation.Id,
                    PickUpTimeStamp = DateTime.Now.TimeOfDay,
                    DropUpTimeStamp = null,
                    Duration = null,
                    CreatedBy = isCustomerExist.UserName,
                    ModifyBy = null,
                    CreatedOn = DateTime.Now,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.Rides.Add(newRide);
                _unitOfWork.SaveChanges();
        

                var vehicle = new VehicleRequest
                {
                    VehicleType = request.VehicleType
                };

                int? driver = await _rideService.SuitableDriver(newRide, vehicle);

                if (driver == 0)
                {
                    newRide.StatusId = isUnAvailableStatus.Id;
                    newRide.IsDeleted = true;
                    _unitOfWork.SaveChanges();
                    return new RideResponse("No Driver Available. You can try after sometime", ResponseResultEnum.Warning);
                }

                newRide.DriverId = driver;
                newRide.StatusId = isWaitingStatus.Id;
                _unitOfWork.SaveChanges();

                return new RideResponse("Searching For Ride", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideDetailResponse> RideDetail()
        {
            try
            {
                var username = LoginUserName();
             
                var isCustomerExist = await _unitOfWork.UserDetails.Find(customer => customer.UserName == username && customer.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Ride") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRide);

                var isAcceptStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Accept") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isAcceptStatus);

                var isInRideStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "InRide") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isInRideStatus);

                var ride = await _unitOfWork.Rides.Find(ride => ride.UserId == isCustomerExist.Id && (ride.StatusId == isAcceptStatus.Id|| ride.StatusId == isInRideStatus.Id || ride.StatusId == isInRideStatus.Id) && ride.IsDeleted == false);
                Assertion.IsNullOrNot(ride);

                var driverDetail = await _unitOfWork.UserDetails.Find(driver => driver.Id == ride.DriverId);
                Assertion.IsNullOrNot(driverDetail);

                var driverVehicleDetail = await _unitOfWork.Drivers.Find(driver => driver.DriverId == driverDetail.Id);
                Assertion.IsNullOrNot(driverVehicleDetail);

                var vehicleDetail = await _unitOfWork.Vehicles.Find(vehicle => vehicle.Id == driverVehicleDetail.VehicleId);
                Assertion.IsNullOrNot(vehicleDetail);

                var paymentDetail = await _unitOfWork.Payments.Find(pay => pay.Id == ride.PaymentId);
                Assertion.IsNullOrNot(paymentDetail);

                var paymentMode = await _unitOfWork.PaymentModes.Find(pay => pay.Id == paymentDetail.PayModeId);
                Assertion.IsNullOrNot(paymentMode);

                var rideDetail = new RideDetail
                {
                    EstimateArrival = ride.PickUpTimeStamp,
                    EstimateDropUpTime = ride.DropUpTimeStamp,
                    PayMode = paymentMode.PaymentMode1,
                    Amount = paymentDetail.Amount,
                    FirstName = driverDetail.FirstName,
                    LastName = driverDetail.LastName,
                    Gender = driverDetail.Gender,
                    PhoneNumber = driverDetail.PhoneNumber,
                    VehicleName = vehicleDetail.VehicleName,
                    VehicleType = vehicleDetail.VehicleType,
                    VehicleNumber = vehicleDetail.VehicleNumber,
                };

                return new RideDetailResponse(rideDetail,"Ride Details",ResponseResultEnum.Success);
            }
            catch(Exception ex)
            {
                return new RideDetailResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideStatusResponse> RideStatus()
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(type => string.Equals(type.UserName, username) && type.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isStatusType = await _unitOfWork.StatusTypes.Find(type => type.Name == "Ride" && type.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusType);

                var isCancelStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Cancel") && type.StatusTypeId == isStatusType.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isCancelStatus);

                var isAcceptStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Accept") && type.StatusTypeId == isStatusType.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isAcceptStatus);

                var isWaitingStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Waiting") && type.IsDeleted == false && type.StatusTypeId == isStatusType.Id);
                Assertion.IsNullOrNot(isWaitingStatus);

                var isUnAvailableStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "UnAvailable") && type.IsDeleted == false && type.StatusTypeId == isStatusType.Id);
                Assertion.IsNullOrNot(isUnAvailableStatus);

                var isPayStatusType = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Payment") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isPayStatusType);

                var isPendingStatus = await _unitOfWork.Statuses.Find(status => String.Equals(status.Name, "Pending") && status.StatusTypeId == isPayStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isPendingStatus);

                var payment = await _unitOfWork.Payments.Find(pay => pay.StatusId == isPendingStatus.Id && pay.CreatedBy == username && pay.IsDeleted==false);
                if (payment == null)
                    return new RideStatusResponse("This ride is no longer exist", ResponseResultEnum.Success);

                var ride  = await _unitOfWork.Rides.Find(ride => ride.UserId == isCustomerExist.Id && ride.PaymentId == payment.Id);
                Assertion.IsNullOrNot(ride);

                var statusName = await _unitOfWork.Statuses.Find(status => status.Id == ride.StatusId);
                if (statusName != null)
                    return new RideStatusResponse(statusName.Name, "Ride", ResponseResultEnum.Success);

                return new RideStatusResponse("Still Searching", ResponseResultEnum.Warning);

            }
            catch (Exception ex)
            {
                return new RideStatusResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideHistoryResponse> RideHistory()
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(customer => string.Equals(customer.UserName, username) && customer.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isPayStatusType = await _unitOfWork.StatusTypes.Find(status => status.Name == "Payment" && status.IsDeleted == false);
                Assertion.IsNullOrNot(isPayStatusType);

                var isPaymenComplete = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Complete") && status.StatusTypeId == isPayStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isPaymenComplete);

                var isRatingStatusType = await _unitOfWork.StatusTypes.Find(status => status.Name == "Rating" && status.IsDeleted == false);
                Assertion.IsNullOrNot(isRatingStatusType);

                var isRatingComplete = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Complete") && status.StatusTypeId == isRatingStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isRatingComplete);

                var rideList = await _unitOfWork.Rides.FindList(r => r.UserId == isCustomerExist.Id && r.IsDeleted == true && (r.StatusId == isPaymenComplete.Id || r.StatusId == isRatingComplete.Id));
                if(rideList==null||rideList.Count==0)
                    return new RideHistoryResponse("No Rides Found", ResponseResultEnum.Warning);

                var rideHistoryList = new List<RideHistory>();
                foreach (var ride in rideList)
                {
                    var driverDetail = await _unitOfWork.UserDetails.Find(driver => driver.Id == ride.DriverId);
                    var pickUpStreet = await _unitOfWork.Locations.Find(location => location.Id == ride.PickUpId);
                    var pickUpArea = await _unitOfWork.Areas.Find(area => area.Id == pickUpStreet.AreaId);
                    var pickUpCity = await _unitOfWork.Cities.Find(city => city.Id == pickUpArea.CityId);
                    var pickUpState = await _unitOfWork.States.Find(state => state.Id == pickUpCity.StateId);

                    var destinationStreet = await _unitOfWork.Locations.Find(location => location.Id == ride.DestinationId);
                    var destinationArea = await _unitOfWork.Areas.Find(area => area.Id == destinationStreet.AreaId);
                    var destinationCity = await _unitOfWork.Cities.Find(city => city.Id == destinationArea.CityId);
                    var destinationState = await _unitOfWork.States.Find(state => state.Id == destinationCity.StateId);

                    var paymentDetail = await _unitOfWork.Payments.Find(pay => pay.Id == ride.PaymentId);
                    var paymentMode = await _unitOfWork.PaymentModes.Find(pay => pay.Id == paymentDetail.PayModeId);

                    var rating = await _unitOfWork.Ratings.Find(rating => rating.RideId == ride.Id);
                    int rate = 0;
                    
                    if (rating != null)
                    {
                        rate = (int)rating.DriverRating;
                    }

                    var rideHistory = new RideHistory
                    {
                        PickUpStreet = pickUpStreet.Street,
                        PickUpArea = pickUpArea.Name,
                        PickUpCity = pickUpCity.Name,
                        PickUpState = pickUpState.Name,
                        DestinationStreet = destinationStreet.Street,
                        DestinationArea = destinationArea.Name,
                        DestinationCity = destinationCity.Name,
                        DestinationState = destinationState.Name,
                        PayMode = paymentMode.PaymentMode1,
                        Amount = paymentDetail.Amount,
                        FirstName = driverDetail.FirstName,
                        LastName = driverDetail.LastName,
                        Rating = rate,
                    };
                    rideHistoryList.Add(rideHistory);
                }
                return new RideHistoryResponse(rideHistoryList, "Customer Ride History", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideHistoryResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> CancelRide(int RideId,CancellationRequest request)
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(customer => string.Equals(customer.UserName, username) && customer.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isStatusType = await _unitOfWork.StatusTypes.Find(type => type.Name == "Ride" && type.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusType);

                var isRequestStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Request") && type.StatusTypeId == isStatusType.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isRequestStatus);

                var isCancelStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Cancel") && type.StatusTypeId == isStatusType.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isCancelStatus);

                var isAcceptStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Accept") && type.StatusTypeId == isStatusType.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isAcceptStatus);

                var isWaitingStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Waiting") && type.IsDeleted == false && type.StatusTypeId == isStatusType.Id);
                Assertion.IsNullOrNot(isWaitingStatus);

                var isDeclineStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Decline") && type.IsDeleted == false && type.StatusTypeId == isStatusType.Id);
                Assertion.IsNullOrNot(isDeclineStatus);

                var isRide = await _unitOfWork.Rides.Find(ride => ride.Id == RideId && ride.UserId == isCustomerExist.Id && ride.IsDeleted==false);
                if (isRide == null)
                    return new RideResponse("This ride is no longer exist", ResponseResultEnum.Success);

                var isPayment = await _unitOfWork.Payments.Find(pay => pay.Id == isRide.PaymentId);
                Assertion.IsNullOrNot(isPayment);

                var settingType = await _unitOfWork.SettingTypes.Find(s => s.Name == "Cancellation");
                Assertion.IsNullOrNot(settingType);

                var setting = await _unitOfWork.Settings.Find(s => s.Name == request.Reason && s.SettingTypeId == settingType.Id);
                if(setting == null)
                    return new RideResponse("Enter Valid Reason", ResponseResultEnum.Success);

                if (isRide.StatusId == isRequestStatus.Id || isRide.StatusId == isAcceptStatus.Id || isRide.StatusId == isDeclineStatus.Id || isRide.StatusId == isWaitingStatus.Id)
                {
                    var driver = await _unitOfWork.Drivers.Find(driver => driver.DriverId == isRide.DriverId);
                    var customer = await _unitOfWork.UserDetails.Find(customer => customer.Id == isRide.UserId);
                    if (driver != null)
                    {
                        driver.IsAvailable = true;
                        isRide.DriverId = null;
                        isRide.StatusId = isCancelStatus.Id;
                        if (request.Reason == setting.Name)
                        {
                            int amount = (int)(setting.Charge * setting.Factor);
                            isPayment.Amount = (int?)(amount * 0.5);
                            customer.DueAmount = amount;
                        }
                        isRide.IsDeleted = true;
                        isPayment.IsDeleted= true;
                        _unitOfWork.SaveChanges();
                        return new RideResponse("You have Cancelled Ride. Amount Added to Due Amount", ResponseResultEnum.Success);
                    }

                    isRide.StatusId = isCancelStatus.Id;
                    driver.IsAvailable = true;
                    isRide.DriverId = null;
                    if (request.Reason == setting.Name)
                    {
                        int amount = (int)(setting.Charge * setting.Factor);
                        isPayment.Amount = (int?)(amount * 0.5);
                        customer.DueAmount = amount;
                    }
                    isRide.IsDeleted = true;
                    isPayment.IsDeleted = true;
                    _unitOfWork.SaveChanges();
                    return new RideResponse("You have Cancelled Ride. Amount Added to Due Amount", ResponseResultEnum.Warning);
                }

                return new RideResponse("Cancellation Cannot be Done", ResponseResultEnum.Warning);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> RatingByUser(int RideId,RideRatingRequest request)
        {
            try
            {
                var username = LoginUserName();
              
                var isCustomerExist = await _unitOfWork.UserDetails.Find(customer => string.Equals(customer.UserName, username) && customer.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Ride") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRide);

                var isCompleteStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Complete") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isCompleteStatus);

                var isRatingStatusType = await _unitOfWork.StatusTypes.Find(status => status.Name == "Rating" && status.IsDeleted == false);
                Assertion.IsNullOrNot(isRatingStatusType);

                var isRatingComplete = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Complete") && status.StatusTypeId == isRatingStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isRatingComplete);

                var ride = await _unitOfWork.Rides.Find(r => r.Id == RideId && r.UserId == isCustomerExist.Id && r.StatusId == isCompleteStatus.Id && r.IsDeleted==true);
                if (ride == null)
                    return new RideResponse("Ride is left with payment process", ResponseResultEnum.Warning);


                var ifRatingExist = await _unitOfWork.Rides.IsExist(r => r.Id == RideId && r.UserId == isCustomerExist.Id && r.StatusId == isRatingComplete.Id && r.IsDeleted == true);
                if(ifRatingExist)
                    return new RideResponse("You have Already Provided Rating For this Ride", ResponseResultEnum.Success);

                var isRideRatingExist = await _unitOfWork.Ratings.Find(r => r.RideId == ride.Id);

                if (isRideRatingExist != null)
                {
                    isRideRatingExist.DriverRating = request.Rating;
                    ride.IsDeleted = true;
                    _unitOfWork.SaveChanges();
                    return new RideResponse("Thanks For FeedBack", ResponseResultEnum.Success);
                }

                var rating = new Rating
                {
                    RideId = ride.Id,
                    UserRating = null,
                    DriverRating = request.Rating,
                };
                _unitOfWork.Ratings.Add(rating);
                _unitOfWork.SaveChanges();

                return new RideResponse("Thanks For FeedBack", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}