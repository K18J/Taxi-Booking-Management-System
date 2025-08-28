using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public interface IAdminService
    {
        Task<UserListReponse> UserDetails();
        Task<UserDetailResponse> Add(UserDetailRequest request);
        Task<UserDetailResponse> Delete(int? id);
        Task<UserDetailResponse> Update(int? id, UserDetailRequest request);
    }
}