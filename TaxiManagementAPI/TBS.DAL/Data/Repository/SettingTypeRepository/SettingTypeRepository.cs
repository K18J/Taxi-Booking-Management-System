namespace TBS.DAL
{
    public class SettingTypeRepository : GenericRepository<SettingType>, ISettingTypeRepository
    {
        public SettingTypeRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
