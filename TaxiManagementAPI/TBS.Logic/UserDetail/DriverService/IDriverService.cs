using TBS.API;

namespace TBS.Logic
{
    public interface IDriverService
    {
        Task<UserDetailResponse> Add(DriverDetailRequest request);
        Task<UserDetailResponse> Delete(int? id);
        Task<UserDetailResponse> Update(int? id, UserDetailRequest request);
    }
}
