using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public interface ISettingService
    {
        Task<SettingResponse> Add(SettingRequest request);
        Task<SettingResponse> Delete(int? id);
        Task<SettingResponse> Update(int? id, SettingRequest request);
        Task<List<Setting>> Settings();
    }
}
