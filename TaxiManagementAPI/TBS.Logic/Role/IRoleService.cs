using TBS.API;

namespace TBS.Logic
{
    public interface IRoleService
    {
        Task<RoleResponse> Add(RoleRequest request);
        Task<RoleResponse> Delete(int? id);
        Task<RoleResponse> Update(int? id, RoleRequest request);
        Task<RoleListResponse> Roles();
    }
}
