using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class StateService : IStateService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        public StateService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<StateResponse> Add(StateRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (request.StateName == null || request.StateName == "")
                    return new StateResponse("State Name Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isStateExist = await _unitOfWork.States.Find(type => string.Equals(type.Name, request.StateName) && type.IsDeleted == false);

                if (isStateExist != null)
                    return new StateResponse("State Name Does Not Exist", ResponseResultEnum.Warning);

                var newState = new State
                {
                    Name = request.StateName,
                    CreatedBy = null,
                    CreatedOn = DateTime.Now,
                    ModifyBy = username,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.States.Add(newState);
                _unitOfWork.SaveChanges();

                return new StateResponse("State Name Added", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new StateResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<StateResponse> Delete(int? id)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new StateResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                var isStateExist = await _unitOfWork.States.Find(type => type.Id == id);

                if (isStateExist == null)
                    return new StateResponse("State Name Does Not Exist", ResponseResultEnum.Warning);

                isStateExist.IsDeleted = true;
                isStateExist.ModifyOn = DateTime.Now;
                isStateExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                var isCityExist = await _unitOfWork.Cities.FindList(type => type.StateId == isStateExist.Id);

                foreach (var city in isCityExist)
                {
                    var isAreaExist = await _unitOfWork.Areas.Find(type => type.CityId == city.Id);
                    isAreaExist.IsDeleted = true;
                    city.IsDeleted = true;
                    _unitOfWork.SaveChanges();
                }

                return new StateResponse("State Name Deleted", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new StateResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<StateResponse> Update(int? id, StateRequest request)
        {
            try
            {
                var username = LoginUserName();
                if (id == null || id == 0)
                    return new StateResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                if (request.StateName == null || request.StateName == "")
                    return new StateResponse("State Name Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isStateExist = await _unitOfWork.States.Find(type => type.Id == id);

                if (isStateExist == null)
                    return new StateResponse("State Name Does Not Exist", ResponseResultEnum.Warning);

                isStateExist.Name = request.StateName;
                isStateExist.ModifyOn = DateTime.Now;
                isStateExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new StateResponse("State Name Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new StateResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<StateListResponse> States()
        {
            try
            {
                var states = await _unitOfWork.States.FindList(state => state.IsDeleted == false);
                var stateList = new List<string>();
                foreach (var state in states)
                {
                    if (state.Name != null)
                        stateList.Add(state.Name);
                }
                if (stateList == null)
                    return new StateListResponse("State List Is Empty", ResponseResultEnum.Warning);

                return new StateListResponse("State List", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new StateListResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}