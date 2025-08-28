using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;

        private string? LoginUserName()
        {
            return _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
        public CustomerService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<UserDetailResponse> Add(UserDetailRequest request)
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

                var isCustomerExist = await _unitOfWork.UserDetails.Find(type => string.Equals(type.UserName, request.UserName )&& type.IsDeleted==false);

                if (isCustomerExist != null)
                    return new UserDetailResponse("UserName Already Exist", ResponseResultEnum.Warning);

                var isRoleExist = await _unitOfWork.Roles.Find(role => String.Equals(role.Name, "Customer"));

                if (isRoleExist == null)
                    return new UserDetailResponse("Role Does not Exist", ResponseResultEnum.Warning);

                var newCustomer = new UserDetail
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

                _unitOfWork.UserDetails.Add(newCustomer);
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("New Customer Added", ResponseResultEnum.Success);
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

                var isCustomerExist = await _unitOfWork.UserDetails.Find(type => type.Id == id && type.IsDeleted==false);

                if (isCustomerExist == null)
                    return new UserDetailResponse("Customer Not Exist", ResponseResultEnum.Warning);

                isCustomerExist.IsDeleted = true;
                isCustomerExist.ModifyOn = DateTime.Now;
                isCustomerExist.ModifyBy = username;
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("Customer Deleted", ResponseResultEnum.Warning);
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

                var isCustomerExist = await _unitOfWork.UserDetails.Find(type => type.Id == id && type.IsDeleted==false && type.UserName==username);

                if (isCustomerExist == null)
                    return new UserDetailResponse("Customer Not Exist", ResponseResultEnum.Warning);

                var isCustomerUsername = await _unitOfWork.UserDetails.Find(type => string.Equals(type.UserName, request.UserName) && type.IsDeleted == false);

                if (isCustomerUsername != null)
                    return new UserDetailResponse("Customer Already Exist with same Username", ResponseResultEnum.Warning);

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

                isCustomerExist.UserName = request.UserName;
                isCustomerExist.Password = request.Password;
                isCustomerExist.FirstName = request.FirstName;
                isCustomerExist.LastName = request.LastName;
                isCustomerExist.Email = request.Email;
                isCustomerExist.Dob = request.Dob;
                isCustomerExist.Gender = request.Gender;
                isCustomerExist.PhoneNumber = request.PhoneNumber;
                isCustomerExist.Wallet = request.Wallet;
                isCustomerExist.ModifyBy = username;
                isCustomerExist.ModifyOn = DateTime.Now;
                _unitOfWork.SaveChanges();

                return new UserDetailResponse("Customer Details Updated", ResponseResultEnum.Success);
            }
            catch (Exception ex)
            {
                return new UserDetailResponse(ex.Message, ResponseResultEnum.Exception);
            }
        }
    }
}