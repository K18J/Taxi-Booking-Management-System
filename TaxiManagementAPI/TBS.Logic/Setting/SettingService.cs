using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class SettingService : ISettingService
    {
        private readonly IUnitOfWork _unitOfWork;
        public SettingService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<SettingResponse> Add(SettingRequest request)
        {
            try
            {
                if (request.Name == null || request.Name == "")
                    return new SettingResponse("Status Type Cannot Be Null or Empty", ResponseResultEnum.Warning);

                var isSettingTypeExist = await _unitOfWork.SettingTypes.Find(type => string.Equals(type.Name, request.SettingType) && type.IsDeleted == false);

                if (isSettingTypeExist != null)
                    return new SettingResponse("Status Type Cannot Be Null or Empty", ResponseResultEnum.Warning);

                var newSettingType = new SettingType
                {
                    Name = request.SettingType,
                    CreatedBy = null,
                    CreatedOn = DateTime.Now,
                    ModifyBy = null,
                    ModifyOn = null,
                    IsDeleted = false
                };

                _unitOfWork.SettingTypes.Add(newSettingType);
                _unitOfWork.SaveChanges();


                return new SettingResponse("Setting Type Added", ResponseResultEnum.Success);

            }
            catch (Exception ex)
            {
                return new SettingResponse(ex.Message, ResponseResultEnum.Exception);

            }
        }

        public async Task<SettingResponse> Delete(int? id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Setting>> Settings()
        {
            throw new NotImplementedException();
        }

        public async Task<SettingResponse> Update(int? id, SettingRequest request)
        {
            throw new NotImplementedException();
        }
    }
}
