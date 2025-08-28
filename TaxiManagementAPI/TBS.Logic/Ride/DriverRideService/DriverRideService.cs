using Microsoft.AspNetCore.Http;
using System.Net;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class DriverRideService : IDriverRideService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILocationService _locationService;
        private readonly IRideService _rideService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public DriverRideService(IUnitOfWork unitOfWork, ILocationService locationService, IHttpContextAccessor httpContextAccessor, IRideService rideService)
        {
            _unitOfWork = unitOfWork;
            _locationService = locationService;
            _httpContextAccessor = httpContextAccessor;
            _rideService = rideService;
        }

        public async Task<RequestDetailResponse> GetRideRequest()
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(driver => driver.UserName == username && driver.IsDeleted==false);
                Assertion.IsNullOrNot(isCustomerExist);

                var requestDetails = new List<RequestDetail>();

                var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => status.Name == "Ride" && status.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRide);

                var isRequestStatus = await _unitOfWork.Statuses.Find(type => String.Equals(type.Name, "Request") && type.IsDeleted == false && type.StatusTypeId == isStatusTypeRide.Id);
                Assertion.IsNullOrNot(isRequestStatus);

                var isWaitingStatus = await _unitOfWork.Statuses
                                     .Find(status => string.Equals(status.Name, "Waiting") && status.IsDeleted == false && status.StatusTypeId == isStatusTypeRide.Id);
                Assertion.IsNullOrNot(isWaitingStatus);

                var ride = await _unitOfWork.Rides.Find(ride => ride.DriverId == isCustomerExist.Id && ride.StatusId == isWaitingStatus.Id && ride.IsDeleted==false);
                if (ride == null)
                    return new RequestDetailResponse("No Request Found Yet", ResponseResultEnum.Warning);

                var customer = await _unitOfWork.UserDetails.Find(customer => customer.Id == ride.UserId && customer.IsDeleted==false);
                Assertion.IsNullOrNot(customer);

                var pickUp = await _unitOfWork.Locations.Find(location => location.Id == ride.PickUpId && location.IsDeleted==false);
                Assertion.IsNullOrNot(pickUp);

                var pickUpArea = await _unitOfWork.Areas.Find(area => area.Id == pickUp.AreaId && area.IsDeleted==false);
                Assertion.IsNullOrNot(pickUpArea);

                var pickUpCity = await _unitOfWork.Cities.Find(city => city.Id == pickUpArea.CityId && city.IsDeleted==false);
                Assertion.IsNullOrNot(pickUpCity);

                var pickUpState = await _unitOfWork.States.Find(state => state.Id == pickUpCity.StateId && state.IsDeleted==false);
                Assertion.IsNullOrNot(pickUpState);

                var dropOff = await _unitOfWork.Locations.Find(location => location.Id == ride.DestinationId);
                Assertion.IsNullOrNot(dropOff);

                var dropOffArea = await _unitOfWork.Areas.Find(area => area.Id == dropOff.AreaId);
                Assertion.IsNullOrNot(dropOffArea);

                var dropOffCity = await _unitOfWork.Cities.Find(city => city.Id == dropOffArea.CityId);
                Assertion.IsNullOrNot(dropOffCity);

                var dropOffState = await _unitOfWork.States.Find(state => state.Id == dropOffCity.StateId);
                Assertion.IsNullOrNot(dropOffState);

                var rideRequest = new RequestDetail
                {
                    Username = customer.UserName,
                    RideToken = ride.RideToken,
                    PickUpStreet = pickUp.Street,
                    PickUpArea = pickUpArea.Name,
                    PickUpCity = pickUpCity.Name,
                    PickUpState = pickUpState.Name,
                    DestinationStreet = dropOff.Street,
                    DestinationArea = dropOffArea.Name,
                    DestinationCity = dropOffCity.Name,
                    DestinationState = dropOffState.Name,
                };
                requestDetails.Add(rideRequest);

                if(rideRequest==null)
                    return new RequestDetailResponse("Detail Cannot be fetch", ResponseResultEnum.Warning);

                return new RequestDetailResponse(requestDetails, "", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RequestDetailResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> ConfirmRide(int RideId)
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(driver => driver.UserName == username);
                Assertion.IsNullOrNot(isCustomerExist);

                var ride = await _unitOfWork.Rides.Find(ride => ride.Id == RideId && ride.IsDeleted==false);
                if (ride == null)
                    return new RideResponse("This ride no longer Exist", ResponseResultEnum.Warning);

                var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => status.Name == "Ride" && status.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRide);

                var isAcceptStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Accept"));
                Assertion.IsNullOrNot(isAcceptStatus);

                ride.StatusId = isAcceptStatus.Id;
                ride.ModifyBy = username;
                ride.ModifyOn = DateTime.Now;
                _unitOfWork.SaveChanges();

                return new RideResponse("You have Accepted the ride", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> DeclineRide(int RideId)
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(driver => driver.UserName == username && driver.IsDeleted==false);
                Assertion.IsNullOrNot(isCustomerExist);

                var ride = await _unitOfWork.Rides.Find(ride => ride.Id == RideId && ride.IsDeleted == false);
                if (ride == null)
                    return new RideResponse("This ride no longer Exist", ResponseResultEnum.Warning);

                var driver = await _unitOfWork.Drivers.Find(driver => driver.DriverId == ride.DriverId && driver.IsDeleted==false);
                Assertion.IsNullOrNot(driver);

                var vehicle = await _unitOfWork.Vehicles.Find(vehicle => vehicle.Id == driver.VehicleId);
                Assertion.IsNullOrNot(vehicle);

                var vehicleType = new VehicleRequest
                {
                    VehicleType = vehicle.VehicleType
                };

                var declineRide = new Decline
                {
                    RideId = RideId,
                    DriverId = ride.DriverId,
                };
                _unitOfWork.Declines.Add(declineRide);
                _unitOfWork.SaveChanges();

                var isDeclineStatus = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Decline") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isDeclineStatus);

                ride.StatusId = isDeclineStatus.Id;
                ride.DriverId = null;
                driver.IsAvailable = true;
                _unitOfWork.SaveChanges();

                #region Checks

                var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name ,"Ride") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRide);

                var isUnAvailableStatus = await _unitOfWork.Statuses
                                          .Find(status => string.Equals(status.Name, "UnAvailable") && status.IsDeleted == false && status.StatusTypeId == isStatusTypeRide.Id);
                Assertion.IsNullOrNot(isUnAvailableStatus);

                var isWaitingStatus = await _unitOfWork.Statuses
                                      .Find(status => string.Equals(status.Name, "Waiting") && status.IsDeleted == false && status.StatusTypeId == isStatusTypeRide.Id);
                Assertion.IsNullOrNot(isWaitingStatus);

                #endregion

                int? newDriver = await _rideService.SuitableDriver(ride, vehicleType);

                if (newDriver == 0)
                {
                    ride.StatusId = isUnAvailableStatus.Id;
                    ride.DriverId = null;
                    ride.IsDeleted = true;
                    var payment = await _unitOfWork.Payments.Find(pay => pay.Id == ride.PaymentId && pay.IsDeleted == false);
                    payment.IsDeleted= true; 
                    _unitOfWork.SaveChanges();
                    return new RideResponse("You Have Decline the Ride Successfully", ResponseResultEnum.Success);
                }
                ride.StatusId = isWaitingStatus.Id;
                ride.DriverId = newDriver;
                var currentDriver = await _unitOfWork.Drivers.Find(driver => driver.DriverId == newDriver && driver.IsDeleted == false);
                currentDriver.IsAvailable = false;
                _unitOfWork.SaveChanges();

                return new RideResponse("You Have Decline the Ride Successfully", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> UpdateRideStatusToInRide()
        {
            try
            {
                var username = LoginUserName();
                #region Checks
                var isCustomerExist = await _unitOfWork.UserDetails.Find(driver => string.Equals(driver.UserName, username) && driver.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Ride") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRide);

                var isAcceptStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Accept") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isAcceptStatus);

                var isCancelStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Cancel") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isCancelStatus);

                var isInRideStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "InRide") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isInRideStatus);
                #endregion

                var ride = await _unitOfWork.Rides.Find(ride => ride.DriverId == isCustomerExist.Id && ride.StatusId == isAcceptStatus.Id && ride.IsDeleted==false);
                if (ride == null)
                    return new RideResponse("The ride is cancelled by the customer", ResponseResultEnum.Warning);

                var availableDriver = await _unitOfWork.Drivers.Find(d => d.DriverId == ride.DriverId);
                var currentCustomer = await _unitOfWork.UserDetails.Find(d => d.Id == ride.UserId);

                var driverCurrentLocation = await _unitOfWork.Locations.Find(location => location.Id == availableDriver.CurrentLocationId);
                var customerPickupLocation = await _unitOfWork.Locations.Find(location => location.Id == ride.PickUpId);
                var customerDropOffLocation = await _unitOfWork.Locations.Find(location => location.Id == ride.DestinationId);

                var reachingDistance = (int)_rideService.CalculateDistance(customerPickupLocation.Latitude, driverCurrentLocation.Latitude, customerPickupLocation.Longitude, driverCurrentLocation.Longitude);

                int estimateArrivalTime = (int)(reachingDistance * 1000 / 250);
                TimeSpan estimateTimeSpan = TimeSpan.FromSeconds(estimateArrivalTime);

                var DroppingDistance = (int)_rideService.CalculateDistance(customerPickupLocation.Latitude, customerDropOffLocation.Latitude, customerPickupLocation.Longitude, customerDropOffLocation.Longitude);

                int estimateDroppedTime = (int)(DroppingDistance * 1000 / 250);
                TimeSpan DroppedTimeSpan = TimeSpan.FromSeconds(estimateDroppedTime);

                ride.PickUpTimeStamp = DateTime.Now.TimeOfDay.Add(estimateTimeSpan);
                ride.DropUpTimeStamp = DateTime.Now.TimeOfDay.Add(DroppedTimeSpan);

                if (ride.StatusId == isCancelStatus.Id)
                    return new RideResponse("Current Ride is Cancelled By User", ResponseResultEnum.Warning);

                var driverDetail = await _unitOfWork.UserDetails.Find(driver => driver.Id == ride.DriverId && driver.IsDeleted==false);
                Assertion.IsNullOrNot(driverDetail);

                var updateDriverLocation = await _unitOfWork.Drivers.Find(driver => driver.DriverId == driverDetail.Id && driver.IsDeleted==false);
                Assertion.IsNullOrNot(updateDriverLocation);

                if (ride.StatusId == isAcceptStatus.Id || ride.StatusId != isCancelStatus.Id)
                {
                    updateDriverLocation.CurrentLocationId = ride.PickUpId;
                    ride.StatusId = isInRideStatus.Id;
                }

                _unitOfWork.SaveChanges();

                return new RideResponse("Ride Started from PickUp Location", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> UpdateRideStatusToComplete()
        {
            var username = LoginUserName();
            
            var isCurrentDriver = await _unitOfWork.UserDetails.Find(type => string.Equals(type.UserName, username) && type.IsDeleted == false);
            Assertion.IsNullOrNot(isCurrentDriver);

            var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Ride") && status.IsDeleted == false);
            Assertion.IsNullOrNot(isStatusTypeRide);

            var isInRideStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "InRide") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
            Assertion.IsNullOrNot(isInRideStatus);

            var isCompleteStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Complete") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
            Assertion.IsNullOrNot(isCompleteStatus);

            var ride = await _unitOfWork.Rides.Find(r => r.DriverId == isCurrentDriver.Id && r.StatusId == isInRideStatus.Id && r.IsDeleted==false);
            if (ride == null)
                return new RideResponse("The ride is cancelled by the customer", ResponseResultEnum.Warning);

            var updateDriverLocation = await _unitOfWork.Drivers.Find(driver => driver.DriverId == ride.DriverId && driver.IsDeleted == false);
            Assertion.IsNullOrNot(updateDriverLocation);

            TimeSpan duration = ((TimeSpan)(ride.PickUpTimeStamp - ride.DropUpTimeStamp));

            if (ride.StatusId == isInRideStatus.Id)
            {
                updateDriverLocation.CurrentLocationId = ride.DestinationId;
                updateDriverLocation.IsAvailable= true;
                ride.StatusId = isCompleteStatus.Id;
                ride.DropUpTimeStamp = DateTime.Now.TimeOfDay;
                ride.Duration = DateTime.Now.TimeOfDay.Add(duration.Duration());

            }
            _unitOfWork.SaveChanges();

            return new RideResponse("Reached to Drop off Location", ResponseResultEnum.Success);
        }

        public async Task<RideResponse> RatingByDriver(int RideId,RideRatingRequest request)
        {
            try
            {
                var username = LoginUserName();
                var isCustomerExist = await _unitOfWork.UserDetails.Find(driver => string.Equals(driver.UserName, username) && driver.IsDeleted == false);
                Assertion.IsNullOrNot(isCustomerExist);

                var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Ride") && status.IsDeleted == false);
                Assertion.IsNullOrNot(isStatusTypeRide);

                var isCompleteStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Complete") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
                Assertion.IsNullOrNot(isCompleteStatus);

                var isRatingStatusType = await _unitOfWork.StatusTypes.Find(status => status.Name == "Rating" && status.IsDeleted == false);
                Assertion.IsNullOrNot(isRatingStatusType);

                var isRatingComplete = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Complete") && status.StatusTypeId == isRatingStatusType.Id && status.IsDeleted == false);
                Assertion.IsNullOrNot(isRatingComplete);

                var ride = await _unitOfWork.Rides.Find(ride => ride.Id == RideId && ride.DriverId == isCustomerExist.Id && ride.StatusId == isCompleteStatus.Id && ride.IsDeleted==true);
                if (ride == null)
                    return new RideResponse("Ride is left with payment process", ResponseResultEnum.Warning);

                var rideRating = await _unitOfWork.Rides.Find(ride => ride.Id == RideId && ride.DriverId == isCustomerExist.Id &&  ride.IsDeleted == true && ride.StatusId == isRatingComplete.Id);
                if (rideRating == null)
                    return new RideResponse("You have already provided rating for this ride", ResponseResultEnum.Warning);

                var isRideRatingExist = await _unitOfWork.Ratings.Find(rating => rating.RideId == ride.Id);

                if (isRideRatingExist != null)
                {
                    isRideRatingExist.UserRating = request.Rating;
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

        public async Task<RideResponse> DriverUpdateLocation(LocationRequest request)
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(driver => driver.UserName == username);
                Assertion.IsNullOrNot(isCustomerExist);

                var isAreaExist = await _unitOfWork.Areas.Find(type => string.Equals(type.Name, request.Area) && type.IsDeleted == false);
                Assertion.IsNullOrNot(isAreaExist);

                string driverCurrentLocation = request.Street + "," + request.Area + "," + request.City + "," + request.State;

                var address = _locationService.GetLatLngAsync(driverCurrentLocation);
                if(address==null)
                    return new RideResponse("Address Not Exist", ResponseResultEnum.Warning);

                var location = new Location
                {
                    Street = request.Street,
                    AreaId = isAreaExist.Id,
                    Longitude = (decimal)address.Result.Longitude,
                    Latitude = (decimal)address.Result.Latitude,
                    CreatedBy = null,
                    ModifyBy = null,
                    CreatedOn = DateTime.Now,
                    ModifyOn = null,
                };

                _unitOfWork.Locations.Add(location);
                _unitOfWork.SaveChanges();

                var additionalInfo = await _unitOfWork.Drivers.Find(driver => driver.DriverId == isCustomerExist.Id);
                Assertion.IsNullOrNot(additionalInfo);

                additionalInfo.CurrentLocationId = location.Id;
                _unitOfWork.SaveChanges();

                return new RideResponse("Your Location Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> DriverUpdateAvailability(AvailabilityRequest request)
        {
            try
            {
                var username = LoginUserName();

                var isCustomerExist = await _unitOfWork.UserDetails.Find(driver => driver.UserName == username);
                Assertion.IsNullOrNot(isCustomerExist);

                var driverInfo = await _unitOfWork.Drivers.Find(info => info.DriverId == isCustomerExist.Id);
                Assertion.IsNullOrNot(driverInfo);

                if (request.Availability == "Available")
                {
                    driverInfo.IsAvailable = true;
                    _unitOfWork.SaveChanges();
                    return new RideResponse("Your Status Updated To Availability", ResponseResultEnum.Warning);
                }

                if (request.Availability == "Not Available")
                {
                    driverInfo.IsAvailable = false;
                    _unitOfWork.SaveChanges();
                    return new RideResponse("Your Status Updated To UnAvailability", ResponseResultEnum.Warning);
                }

                return new RideResponse("Cannot Be Updated. Please Enter Valid Detail", ResponseResultEnum.Warning);
            }
            catch (Exception ex)
            {
                return new RideResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RideResponse> ConfirmCashPayment(bool confirmPayment)
        {
            var username = LoginUserName();

            var isCustomerExist = await _unitOfWork.UserDetails.Find(driver => string.Equals(driver.UserName, username) && driver.IsDeleted == false);
            Assertion.IsNullOrNot(isCustomerExist);

            var isStatusTypeRide = await _unitOfWork.StatusTypes.Find(status => String.Equals(status.Name, "Ride") && status.IsDeleted == false);
            Assertion.IsNullOrNot(isStatusTypeRide);

            var isCompleteStatus = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, "Complete") && type.StatusTypeId == isStatusTypeRide.Id && type.IsDeleted == false);
            Assertion.IsNullOrNot(isCompleteStatus);

            var isPayStatusType = await _unitOfWork.StatusTypes.Find(status => status.Name == "Payment" && status.IsDeleted == false);
            Assertion.IsNullOrNot(isPayStatusType);

            var isPaymentPending = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Pending") && status.StatusTypeId == isPayStatusType.Id && status.IsDeleted == false);
            Assertion.IsNullOrNot(isPaymentPending);

            var isPaymentComplete = await _unitOfWork.Statuses.Find(status => string.Equals(status.Name, "Complete") && status.StatusTypeId == isPayStatusType.Id && status.IsDeleted == false);
            Assertion.IsNullOrNot(isPaymentComplete);

            var ride = await _unitOfWork.Rides.Find(r => r.DriverId == isCustomerExist.Id && r.StatusId == isCompleteStatus.Id && r.IsDeleted == false);
            if (ride == null)
                return new RideResponse("The ride is cancelled by the customer", ResponseResultEnum.Warning);

            var payment = await _unitOfWork.Payments.Find(payment => payment.Id == ride.PaymentId && payment.StatusId == isPaymentPending.Id && payment.IsDeleted == false);

            if (confirmPayment)
            {
                payment.StatusId = isPaymentComplete.Id;
                _unitOfWork.SaveChanges();
                return new RideResponse("Customer Completed Cash Payment Process",ResponseResultEnum.Success);
            }

            payment.StatusId = isPaymentPending.Id;
            _unitOfWork.SaveChanges();
            return new RideResponse("Customer Didnt Paid Cash Payment", ResponseResultEnum.Success);
        }
    }
}