using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class RoleService : IRoleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        public RoleService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<RoleResponse> Add(RoleRequest request)
        {
            try
            {
                var username = LoginUserName();

                if (request.RoleName == null || request.RoleName == "")
                    return new RoleResponse("RoleName Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isRoleExist = await _unitOfWork.Roles.Find(type => string.Equals(type.Name, request.RoleName) && type.IsDeleted == false);

                if (isRoleExist != null)
                    return new RoleResponse("RoleName Already Exist", ResponseResultEnum.Warning);

                var newRole = new Role
                {
                    Name = request.RoleName,
                    CreatedBy = username,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = DateTime.Now,
                    IsDeleted = false
                };

                _unitOfWork.Roles.Add(newRole);
                _unitOfWork.SaveChanges();

                return new RoleResponse("RoleName Added", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RoleResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RoleResponse> Delete(int? id)
        {
            try
            {
                var username = LoginUserName();

                if (id == null || id == 0)
                    return new RoleResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                var isRoleExist = await _unitOfWork.Roles.Find(type => type.Id == id);

                if (isRoleExist == null)
                    return new RoleResponse("RoleName Does Not Exist", ResponseResultEnum.Warning);

                isRoleExist.IsDeleted = true;
                isRoleExist.ModifyOn = DateTime.Now;
                isRoleExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new RoleResponse("Role Name Deleted", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RoleResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RoleResponse> Update(int? id, RoleRequest request)
        {
            try
            {
                var username = LoginUserName(); ;

                if (id == null || id == 0)
                    return new RoleResponse("Id Cannot be Null or Zero", ResponseResultEnum.Warning);

                if (request.RoleName == null || request.RoleName == "")
                    return new RoleResponse("RoleName Cannot be Null or Empty", ResponseResultEnum.Warning);

                var isRoleExist = await _unitOfWork.Roles.Find(type => type.Id == id);

                if (isRoleExist == null)
                    return new RoleResponse("RoleName Does Not Exist", ResponseResultEnum.Warning);

                isRoleExist.Name = request.RoleName;
                isRoleExist.ModifyOn = DateTime.Now;
                isRoleExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new RoleResponse("Role Name Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RoleResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<RoleListResponse> Roles()
        {
            try
            {
                var roles = await _unitOfWork.Roles.FindList(role => role.IsDeleted == false);
                var roleList = new List<string>();
                foreach (var role in roles)
                {
                    if (role.Name != null)
                        roleList.Add(role.Name);
                }

                if (roleList == null)
                    return new RoleListResponse("No Role Exist", ResponseResultEnum.Warning);

                return new RoleListResponse(roleList, "Role List", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new RoleListResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}