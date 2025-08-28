using TBS.API;

namespace TBS.Logic
{
    public interface ISettingTypeService
    {
        Task<SettingResponse> Add(SettingTypeRequest request);
        Task<SettingResponse> Delete(int? id);
        Task<SettingResponse> Update(int? id, SettingTypeRequest request);
        Task<SettingTypeListResponse> SettingTypes();
    }
}
