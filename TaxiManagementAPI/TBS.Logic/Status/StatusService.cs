using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class StatusService : IStatusService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public StatusService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<StatusResponse> Add(StatusRequest request)
        {
            try
            {
                var username = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var currentLogin = await _unitOfWork.UserDetails.Find(admin => admin.UserName == username);

                if (request.StatusType == null || request.StatusType == "")
                    return new StatusResponse("Status Type Cannot Be Null or Empty", ResponseResultEnum.Warning);



                if (request.Name == null || request.Name == "")
                    return new StatusResponse("Status Type Cannot Be Null or Empty", ResponseResultEnum.Warning);


                var isStatusTypeExist = await _unitOfWork.StatusTypes.Find(type => string.Equals(type.Name, request.StatusType) && type.IsDeleted == false);

                if (isStatusTypeExist == null)
                    return new StatusResponse("Status Type Cannot Be Null or Empty", ResponseResultEnum.Warning);


                var isStatusExist = await _unitOfWork.Statuses.Find(type => string.Equals(type.Name, request.Name) && type.IsDeleted == false);

                if (isStatusExist != null)
                    return new StatusResponse("Status Type Cannot Be Null or Empty", ResponseResultEnum.Warning);

                var newStatus = new Status
                {
                    StatusTypeId = isStatusTypeExist.Id,
                    Name = request.Name,
                    CreatedBy = currentLogin.UserName,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.Statuses.Add(newStatus);
                _unitOfWork.SaveChanges();

                return new StatusResponse("Status Added", ResponseResultEnum.Warning);



            }
            catch (Exception ex)
            {
                return new StatusResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<StatusResponse> Delete(int? id)
        {
            try
            {
                var username = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var currentLogin = await _unitOfWork.UserDetails.Find(admin => admin.UserName == username);

                if (id == null || id == 0)
                    return new StatusResponse("Id Cannot be Null or Zero", ResponseResultEnum.Exception);

                var isStatusExist = await _unitOfWork.Statuses.Find(type => type.Id == id);

                if (isStatusExist == null)
                    return new StatusResponse("Area Not Exist", ResponseResultEnum.Exception);

                isStatusExist.IsDeleted = true;
                isStatusExist.ModifyOn = DateTime.Now;
                isStatusExist.ModifyBy = currentLogin.UserName;
                _unitOfWork.SaveChanges();


                return new StatusResponse("Area Not Exist", ResponseResultEnum.Exception);

            }
            catch (Exception ex)
            {
                return new StatusResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<StatusResponse> Update(int? id, StatusRequest request)
        {
            try
            {
                var username = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var currentLogin = await _unitOfWork.UserDetails.Find(admin => admin.UserName == username);

                if (id == null || id == 0)
                    return new StatusResponse("Id Cannot be Null or Zero", ResponseResultEnum.Exception);

                if (request.StatusType == null || request.StatusType == "")
                    return new StatusResponse("Status Type Cannot Be Null or Empty", ResponseResultEnum.Exception);

                var isStatusTypeExist = await _unitOfWork.StatusTypes.Find(type => string.Equals(type.Name, request.StatusType) && type.IsDeleted == false);

                if (isStatusTypeExist == null)
                    return new StatusResponse("Status Type Not Exist", ResponseResultEnum.Exception);

                if (request.Name == null || request.Name == "")
                    return new StatusResponse("Status Name Cannot Be Null or Empty", ResponseResultEnum.Exception);

                var isStatusExist = await _unitOfWork.Statuses.Find(type => type.Id == id);

                if (isStatusExist == null)
                    return new StatusResponse("Status Not Exist", ResponseResultEnum.Exception);

                isStatusExist.Name = request.Name;
                isStatusExist.StatusTypeId = isStatusTypeExist.Id;
                isStatusExist.ModifyOn = DateTime.Now;
                isStatusExist.ModifyBy = currentLogin.UserName;

                _unitOfWork.SaveChanges();


                return new StatusResponse("Status Name Updated", ResponseResultEnum.Exception);
            }
            catch (Exception ex)
            {
                return new StatusResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<StatusListResponse> Statuses()
        {
            try
            {
                var statuses = await _unitOfWork.Statuses.FindList(status => status.IsDeleted == false);
                var stateList = new List<string>();
                foreach (var status in statuses)
                {
                    if (status.Name != null)
                        stateList.Add(status.Name);
                }
                if (stateList == null)
                    return new StatusListResponse("No Status Present", ResponseResultEnum.Warning);

                return new StatusListResponse(stateList, "", ResponseResultEnum.Success);

            }
            catch (Exception ex)
            {
                return new StatusListResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}
