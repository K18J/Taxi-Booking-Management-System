using TBS.API;

namespace TBS.Logic
{
    public interface ICustomerService
    {
        Task<UserDetailResponse> Add(UserDetailRequest request);
        Task<UserDetailResponse> Delete(int? id);
        Task<UserDetailResponse> Update(int? id, UserDetailRequest request);
    }
}
