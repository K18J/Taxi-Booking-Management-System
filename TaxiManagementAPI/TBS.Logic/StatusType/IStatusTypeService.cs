using TBS.API;

namespace TBS.Logic
{
    public interface IStatusTypeService
    {
        Task<StatusResponse> Add(StatusTypeRequest request);
        Task<StatusResponse> Delete(int? id);
        Task<StatusResponse> Update(int? id, StatusTypeRequest request);
        Task<StatusTypeListResponse> StatusTypes();
    }
}
