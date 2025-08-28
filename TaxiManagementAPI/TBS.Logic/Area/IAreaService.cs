using TBS.API;

namespace TBS.Logic
{
    public interface IAreaService
    {
        Task<AreaResponse> Add(AreaRequest request);
        Task<AreaResponse> Delete(int? id);
        Task<AreaResponse> Update(int? id, AreaRequest request);
        Task<AreaListResponse> Areas();
    }
}
