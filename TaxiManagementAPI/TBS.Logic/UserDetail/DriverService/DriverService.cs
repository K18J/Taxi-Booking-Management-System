using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;


namespace TBS.Logic
{
    public class DriverService : IDriverService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILocationService _locationService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public DriverService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor,ILocationService locationService)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
            _locationService = locationService;
        }

        public async Task<UserDetailResponse> Add(DriverDetailRequest request)
        {
            try
            {
                if (request.UserName == null || request.UserName == "")
                    return new UserDetailResponse("UserName cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Password == null || request.Password == "")
                    return new UserDetailResponse("Password cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.FirstName == null || request.FirstName == "")
                    return new UserDetailResponse("FirstName cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.LastName == null || request.LastName == "")
                    return new UserDetailResponse("LastName cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Email == null || request.Email == "")
                    return new UserDetailResponse("Email cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Dob == null)
                    return new UserDetailResponse("Dob cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Gender == null || request.Gender == "")
                    return new UserDetailResponse("Gender cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.PhoneNumber == null || request.PhoneNumber == "")
                    return new UserDetailResponse("PhoneNumber cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Wallet == null)
                    return new UserDetailResponse("Wallet cannot be Null or Empty", ResponseResultEnum.Warning);


                var isDriverExist = await _unitOfWork.UserDetails.Find(type => string.Equals(type.UserName, request.UserName) && type.IsDeleted==false);

                if (isDriverExist != null)
                    return new UserDetailResponse("UserName Already Exist", ResponseResultEnum.Warning);

                var isRoleExist = await _unitOfWork.Roles.Find(role => String.Equals(role.Name, "Driver"));

                if (isRoleExist == null)
                    return new UserDetailResponse("Role Does not Exist", ResponseResultEnum.Warning);

                var newDriver = new UserDetail
                {
                    RoleId = isRoleExist.Id,
                    UserName = request.UserName,
                    Password = request.Password,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    Dob = request.Dob,
                    Gender = request.Gender,
                    CreatedBy = request.UserName,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.UserDetails.Add(newDriver);
                _unitOfWork.SaveChanges();

                var newVehicle = new Vehicle
                {
                    VehicleName = request.VehicleName,
                    VehicleType = request.VehicleType,
                    VehicleNumber = request.VehicleNumber,
                    CreatedBy = request.UserName,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.Vehicles.Add(newVehicle);
                _unitOfWork.SaveChanges();

                string driverAddress = request.Area + "," + request.City + "," + request.State;

                var address = _locationService.GetLatLngAsync(driverAddress);

                var isAreaExist = await _unitOfWork.Areas.Find(area=>area.Name==request.Area && area.IsDeleted== false);
                if(isAreaExist==null)
                    return new UserDetailResponse("Enter Valid Area", ResponseResultEnum.Success);

                var driverLocation = new Location
                {
                    Street = request.Street,
                    AreaId = isAreaExist.Id,
                    Latitude = (decimal)address.Result.Latitude,
                    Longitude= (decimal)address.Result.Longitude,
                    CreatedBy= request.UserName,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };
                _unitOfWork.Locations.Add(driverLocation);
                _unitOfWork.SaveChanges();

                var driverInfo = new Driver
                {
                    DriverId = newDriver.Id,
                    CurrentLocationId = driverLocation.Id,
                    VehicleId = newVehicle.Id,
                    LicenseNumber = request.LicenseNumber,
                    IsAvailable = request.IsAvailable,
                    CreatedBy = newDriver.UserName,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.Drivers.Add(driverInfo);
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("New Driver Added", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new UserDetailResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<UserDetailResponse> Delete(int? id)
        {
            try
            {
                var username = LoginUserName();
                if (id == null || id == 0)
                    return new UserDetailResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                var isDriverExist = await _unitOfWork.UserDetails.Find(type => type.Id == id && type.IsDeleted==false);

                if (isDriverExist == null)
                    return new UserDetailResponse("Driver Not Exist", ResponseResultEnum.Warning);

                isDriverExist.IsDeleted = true;
                isDriverExist.ModifyOn = DateTime.Now;
                isDriverExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("Driver Deleted", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new UserDetailResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<UserDetailResponse> Update(int? id, UserDetailRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new UserDetailResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                var isDriverExist = await _unitOfWork.UserDetails.Find(type => type.Id == id && type.IsDeleted == false);

                if (isDriverExist == null)
                    return new UserDetailResponse("Driver Not Exist", ResponseResultEnum.Warning);

                if (request.UserName == null || request.UserName == "")
                    return new UserDetailResponse("UserName cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Password == null || request.Password == "")
                    return new UserDetailResponse("Password cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.FirstName == null || request.FirstName == "")
                    return new UserDetailResponse("FirstName cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.LastName == null || request.LastName == "")
                    return new UserDetailResponse("LastName cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Email == null || request.Email == "")
                    return new UserDetailResponse("Email cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Dob == null)
                    return new UserDetailResponse("Dob cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Gender == null || request.Gender == "")
                    return new UserDetailResponse("Gender cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.PhoneNumber == null || request.PhoneNumber == "")
                    return new UserDetailResponse("PhoneNumber cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.Wallet == null)
                    return new UserDetailResponse("Wallet cannot be Null or Empty", ResponseResultEnum.Warning);


                isDriverExist.UserName = request.UserName;
                isDriverExist.Password = request.Password;
                isDriverExist.FirstName = request.FirstName;
                isDriverExist.LastName = request.LastName;
                isDriverExist.Email = request.Email;
                isDriverExist.Dob = request.Dob;
                isDriverExist.Gender = request.Gender;
                isDriverExist.PhoneNumber = request.PhoneNumber;
                isDriverExist.Wallet = request.Wallet;
                isDriverExist.ModifyBy = username;
                isDriverExist.ModifyOn = null;
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("Driver Details Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new UserDetailResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}