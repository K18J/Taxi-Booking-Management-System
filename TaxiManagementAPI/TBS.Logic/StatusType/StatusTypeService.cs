using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class StatusTypeService : IStatusTypeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public StatusTypeService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<StatusResponse> Add(StatusTypeRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (request.StatusType == null || request.StatusType == "")
                    return new StatusResponse("StatusType Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isStatusTypeExist = await _unitOfWork.StatusTypes.Find(type => string.Equals(type.Name, request.StatusType) && type.IsDeleted == false);

                if (isStatusTypeExist != null)
                    return new StatusResponse("StatusType Already Exist", ResponseResultEnum.Warning);

                var newStatusType = new StatusType
                {
                    Name = request.StatusType,
                    CreatedBy = null,
                    CreatedOn = DateTime.Now,
                    ModifyBy = username,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.StatusTypes.Add(newStatusType);
                _unitOfWork.SaveChanges();

                return new StatusResponse("Status Type Added", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new StatusResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<StatusTypeListResponse> StatusTypes()
        {
            try
            {
                var statuses = await _unitOfWork.StatusTypes.FindList(statusType => statusType.IsDeleted == false);
                var statusList = new List<string>();
                foreach (var status in statuses)
                {
                    if (status.Name != null)
                        statusList.Add(status.Name);
                }
                if (statusList == null)
                    return new StatusTypeListResponse("No Status Present", ResponseResultEnum.Warning);

                return new StatusTypeListResponse(statusList, "Status Type List", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new StatusTypeListResponse(ex.Message, ResponseResultEnum.Exception);
            }

        }

        public async Task<StatusResponse> Delete(int? id)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new StatusResponse("Id Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isStatusTypeExist = await _unitOfWork.StatusTypes.Find(type => type.Id == id);

                if (isStatusTypeExist == null)
                    return new StatusResponse("StatusType Does not Exist", ResponseResultEnum.Warning);

                isStatusTypeExist.IsDeleted = true;
                isStatusTypeExist.ModifyBy = username;
                isStatusTypeExist.ModifyOn = DateTime.Now;
                _unitOfWork.SaveChanges();

                return new StatusResponse("StatusType Deleted", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new StatusResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<StatusResponse> Update(int? id, StatusTypeRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new StatusResponse("Id Cannot be Null or Empty", ResponseResultEnum.Warning);

                if (request.StatusType == null || request.StatusType == "")
                    return new StatusResponse("StatusType Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isStatusTypeExist = await _unitOfWork.StatusTypes.Find(type => string.Equals(type.Name, request.StatusType) && type.IsDeleted == false);

                if (isStatusTypeExist == null)
                    return new StatusResponse("StatusType Does not Exist", ResponseResultEnum.Warning);

                isStatusTypeExist.Name = request.StatusType;
                isStatusTypeExist.ModifyBy = username;
                isStatusTypeExist.ModifyOn = DateTime.Now;
                _unitOfWork.SaveChanges();

                return new StatusResponse("StatusType Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new StatusResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}