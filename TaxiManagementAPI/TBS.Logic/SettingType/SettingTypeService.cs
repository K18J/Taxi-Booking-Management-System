using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class SettingTypeService : ISettingTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public SettingTypeService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<SettingResponse> Add(SettingTypeRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (request.SettingType == null || request.SettingType == "")
                    return new SettingResponse("Setting Type Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isSettingTypeExist = await _unitOfWork.SettingTypes.Find(type => string.Equals(type.Name, request.SettingType) && type.IsDeleted == false);

                if (isSettingTypeExist != null)
                    return new SettingResponse("Setting Type Already Exist", ResponseResultEnum.Warning);

                var newSettingType = new SettingType
                {
                    Name = request.SettingType,
                    CreatedBy = username,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.SettingTypes.Add(newSettingType);
                _unitOfWork.SaveChanges();

                return new SettingResponse("Setting Type Added", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new SettingResponse(ex.Message, ResponseResultEnum.Exception);

            }
        }

        public async Task<SettingTypeListResponse> SettingTypes()
        {
            try
            {
                var settingType = await _unitOfWork.SettingTypes.FindList(settingType => settingType.IsDeleted == false);
                var settingTypeList = new List<string>();
                foreach (var type in settingType)
                {
                    if (type.Name != null)
                        settingTypeList.Add(type.Name);
                }

                if (settingTypeList == null)
                    return new SettingTypeListResponse("No Setting Type Exist", ResponseResultEnum.Warning);

                return new SettingTypeListResponse(settingTypeList, "Setting Type List", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new SettingTypeListResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<SettingResponse> Delete(int? id)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new SettingResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                var isSettingTypeExist = await _unitOfWork.SettingTypes.Find(type => type.Id == id);

                if (isSettingTypeExist == null)
                    return new SettingResponse("Setting Type Does Not Exist", ResponseResultEnum.Warning);

                isSettingTypeExist.IsDeleted = true;
                isSettingTypeExist.ModifyOn = DateTime.Now;
                isSettingTypeExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new SettingResponse("Setting Type Deleted", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new SettingResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<SettingResponse> Update(int? id, SettingTypeRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new SettingResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                if (request.SettingType == null || request.SettingType == "")
                    return new SettingResponse("Setting Type Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isSettingTypeExist = await _unitOfWork.SettingTypes.Find(type => string.Equals(type.Name, request.SettingType) && type.IsDeleted == false);

                if (isSettingTypeExist == null)
                    return new SettingResponse("Setting Type Does Not Exist", ResponseResultEnum.Warning);

                isSettingTypeExist.Name = request.SettingType;
                isSettingTypeExist.ModifyOn = DateTime.Now;
                isSettingTypeExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new SettingResponse("Setting Type Updated", ResponseResultEnum.Warning);
            }
            catch (Exception ex)
            {
                return new SettingResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}