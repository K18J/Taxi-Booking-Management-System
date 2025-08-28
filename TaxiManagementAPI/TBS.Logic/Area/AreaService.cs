using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class AreaService : IAreaService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        public AreaService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<AreaResponse> Add(AreaRequest request)
        {
            try
            {
                var username = LoginUserName();

                var isCityExist = await _unitOfWork.Cities.Find(type => string.Equals(type.Name, request.CityName) && type.IsDeleted == false);
                

                var isAreaExist = await _unitOfWork.Areas.Find(type => string.Equals(type.Name, request.AreaName) && type.IsDeleted == false);
                Assertion.IsNullOrNot(isAreaExist);

                var newArea = new Area
                {
                    Name = request.AreaName,
                    CityId = isCityExist.Id,
                    CreatedBy = username,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.Areas.Add(newArea);
                _unitOfWork.SaveChanges();

                return new AreaResponse("Area Name Added", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new AreaResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<AreaResponse> Delete(int? id)
        {
            try
            {
                var username = LoginUserName();

                var isAreaExist = await _unitOfWork.Areas.Find(type => type.Id == id);
                Assertion.IsNullOrNot(isAreaExist);

                isAreaExist.IsDeleted = true;
                isAreaExist.ModifyOn = DateTime.Now;
                isAreaExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new AreaResponse("Area Name Deleted", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new AreaResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<AreaResponse> Update(int? id, AreaRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new AreaResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                if (request.CityName == null || request.CityName == "")
                    return new AreaResponse("City Name Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isCityExist = await _unitOfWork.Cities.Find(type => string.Equals(type.Name, request.CityName) && type.IsDeleted == false);

                if (isCityExist == null)
                    return new AreaResponse("City Name Does Not Exist", ResponseResultEnum.Warning);

                if (request.AreaName == null || request.AreaName == "")
                    return new AreaResponse("Area Name Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isAreaExist = await _unitOfWork.Areas.Find(type => type.Id == id);

                if (isAreaExist == null)
                    return new AreaResponse("Area Name Does not Exist", ResponseResultEnum.Warning);

                isAreaExist.Name = request.AreaName;
                isAreaExist.CityId = isCityExist.Id;
                isAreaExist.ModifyOn = DateTime.Now;
                isAreaExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new AreaResponse("Area Name Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new AreaResponse(ex.Message, ResponseResultEnum.Warning);
            }
        }

        public async Task<AreaListResponse> Areas()
        {
            try
            {
                var areas = await _unitOfWork.Areas.FindList(area => area.IsDeleted == false);
                var areaList = new List<string>();
                foreach (var area in areas)
                {
                    if (area.Name != null)
                        areaList.Add(area.Name);
                }
                if (areaList == null)
                    return new AreaListResponse("No Area Present", ResponseResultEnum.Warning);

                return new AreaListResponse(areaList, "Area List", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new AreaListResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}