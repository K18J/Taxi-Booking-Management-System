using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class AdminService : IAdminService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        public AdminService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserDetailResponse> Add(UserDetailRequest request)
        {
            try
            {
                var username = LoginUserName();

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

                var isAdminExist = await _unitOfWork.UserDetails.Find(type => string.Equals(type.UserName, request.UserName) && type.IsDeleted==false);

                if (isAdminExist != null)
                    return new UserDetailResponse("Admin Already Exist with same Username", ResponseResultEnum.Warning);

                var isRoleExist = await _unitOfWork.Roles.Find(role => String.Equals(role.Name, "Admin"));

                if (isRoleExist == null)
                    return new UserDetailResponse("Role Does Not Exist", ResponseResultEnum.Warning);

                var newAdmin = new UserDetail
                {
                    RoleId = isRoleExist.Id,
                    UserName = request.UserName,
                    Password = request.Password,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    Email = request.Email,
                    Dob = request.Dob,
                    Gender = request.Gender,
                    PhoneNumber = request.PhoneNumber,
                    Wallet = request.Wallet,
                    CreatedBy = username,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.UserDetails.Add(newAdmin);
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("New Admin Added", ResponseResultEnum.Success);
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

                var isAdminExist = await _unitOfWork.UserDetails.Find(type => type.Id == id && type.IsDeleted==false);

                if (isAdminExist == null)
                    return new UserDetailResponse("Admin Does Not Exist", ResponseResultEnum.Warning);

                isAdminExist.ModifyOn = DateTime.Now;
                isAdminExist.IsDeleted = true;
                isAdminExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("Admin Deleted", ResponseResultEnum.Success);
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

                var isAdminExist = await _unitOfWork.UserDetails.Find(type => type.Id == id && type.IsDeleted==false && type.UserName == username);

                if (isAdminExist == null)
                    return new UserDetailResponse("Admin Does Not Exist", ResponseResultEnum.Warning);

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

                var isAdminUsername = await _unitOfWork.UserDetails.Find(type => string.Equals(type.UserName, request.UserName) && type.IsDeleted == false);

                if (isAdminUsername != null)
                    return new UserDetailResponse("Admin Already Exist with same Username", ResponseResultEnum.Warning);

                isAdminExist.UserName = request.UserName;
                isAdminExist.Password = request.Password;
                isAdminExist.FirstName = request.FirstName;
                isAdminExist.LastName = request.LastName;
                isAdminExist.Email = request.Email;
                isAdminExist.Dob = request.Dob;
                isAdminExist.Gender = request.Gender;
                isAdminExist.PhoneNumber = request.PhoneNumber;
                isAdminExist.Wallet = request.Wallet;
                isAdminExist.ModifyBy = username;
                isAdminExist.ModifyOn = DateTime.Now;
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("Admin Details Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new UserDetailResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }

        public async Task<UserListReponse> UserDetails()
        {
            try
            {
                var userDetails = await _unitOfWork.UserDetails.FindList(user=>user.IsDeleted==false);

                if (userDetails == null)
                    return new UserListReponse("No User Present", ResponseResultEnum.Warning);

                var userList = new List<UserDetailList>();

                foreach(var user in userDetails)
                {
                    var roleName = await _unitOfWork.Roles.Find(role => role.Id == user.RoleId);
                    var userDetail = new UserDetailList
                    {
                        RoleName=roleName.Name,
                        UserName = user.UserName,
                        FirstName = user.FirstName,
                        LastName = user.LastName,
                        Gender = user.Gender,
                        PhoneNumber = user.PhoneNumber,
                        Dob = user.Dob,
                        Email = user.Email,
                    };
                    userList.Add(userDetail);
                }

                if(userList != null)
                    return new UserListReponse(userList, "User List", ResponseResultEnum.Success);

                return new UserListReponse("No User Present", ResponseResultEnum.Warning);
            }
            catch (Exception ex) 
            {
                return new UserListReponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}