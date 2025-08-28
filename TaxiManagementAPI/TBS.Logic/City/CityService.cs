using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class CityService : ICityService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        public CityService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<CityResponse> Add(CityRequest request)
        {
            try
            {
                var username = LoginUserName();
                var currentLogin = await _unitOfWork.UserDetails.Find(admin => admin.UserName == username);

                if (request.StateName == null || request.StateName == ""|| request.CityName=="null")
                    return new CityResponse("StateName Cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.CityName == null || request.CityName == "")
                    return new CityResponse("CityName Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isStateExist = await _unitOfWork.States.Find(type => string.Equals(type.Name, request.StateName) && type.IsDeleted == false);

                if (isStateExist == null)
                    return new CityResponse("StateName Does Not Exist", ResponseResultEnum.Warning);

                var isCityExist = await _unitOfWork.Cities.Find(type => string.Equals(type.Name, request.CityName) && type.IsDeleted == false);

                if (isCityExist != null)
                    return new CityResponse("CityName Already Exist", ResponseResultEnum.Warning);

                var newCity = new City
                {
                    Name = request.CityName,
                    StateId = isStateExist.Id,
                    CreatedBy = username,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };
                _unitOfWork.Cities.Add(newCity);
                _unitOfWork.SaveChanges();

                return new CityResponse("CityName Added", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new CityResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<CityResponse> Delete(int? id)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new CityResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                var isCityExist = await _unitOfWork.Cities.Find(type => type.Id == id);

                if (isCityExist == null)
                    return new CityResponse("City Name Does Not Exist", ResponseResultEnum.Warning);

                var isAreaExist = await _unitOfWork.Areas.FindList(type => type.CityId == isCityExist.Id && type.IsDeleted == false);

                foreach (var area in isAreaExist)
                {
                    area.IsDeleted = true;
                    _unitOfWork.SaveChanges();
                }

                isCityExist.IsDeleted = true;
                isCityExist.ModifyOn = DateTime.Now;
                isCityExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new CityResponse("City Name Deleted Along with its Area Name", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new CityResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<CityResponse> Update(int? id, CityRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new CityResponse("Id cannot Be Null or Zer0", ResponseResultEnum.Warning);

                if (request.CityName == null || request.CityName == "")
                    return new CityResponse("CityName Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isCityExist = await _unitOfWork.Cities.Find(type => type.Id == id);

                if (isCityExist == null)
                    return new CityResponse("City Name Does Not Exist", ResponseResultEnum.Warning);

                var isStateExist = await _unitOfWork.States.Find(type => type.Id == isCityExist.StateId);

                if (isStateExist == null)
                    return new CityResponse("State Name Does Not Exist", ResponseResultEnum.Warning);

                isCityExist.Name = request.CityName;
                isCityExist.ModifyOn = DateTime.Now;
                isCityExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new CityResponse("CityName Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new CityResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<CityListResponse> Cities()
        {
            try
            {
                var cities = await _unitOfWork.Cities.FindList(city => city.IsDeleted == false);
                var cityList = new List<string>();
                foreach (var city in cities)
                {
                    if (city.Name != null)
                        cityList.Add(city.Name);
                }
                if (cityList == null)
                    return new CityListResponse("No City Present", ResponseResultEnum.Warning);

                return new CityListResponse(cityList, "City List", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new CityListResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}