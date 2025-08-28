using TBS.API;

namespace TBS.Logic
{
    public interface IStateService
    {
        Task<StateResponse> Add(StateRequest request);
        Task<StateResponse> Delete(int? id);
        Task<StateResponse> Update(int? id, StateRequest request);
        Task<StateListResponse> States();
    }
}