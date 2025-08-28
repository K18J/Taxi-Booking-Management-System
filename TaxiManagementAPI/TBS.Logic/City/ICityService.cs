using TBS.API;

namespace TBS.Logic
{
    public interface ICityService
    {
        Task<CityResponse> Add(CityRequest request);
        Task<CityResponse> Delete(int? id);
        Task<CityResponse> Update(int? id, CityRequest request);
        Task<CityListResponse> Cities();
    }
}