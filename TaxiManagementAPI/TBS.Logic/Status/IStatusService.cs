using TBS.API;

namespace TBS.Logic
{
    public interface IStatusService
    {
        Task<StatusResponse> Add(StatusRequest request);
        Task<StatusResponse> Delete(int? id);
        Task<StatusResponse> Update(int? id, StatusRequest request);
        Task<StatusListResponse> Statuses();
    }
}
