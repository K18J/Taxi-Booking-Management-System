namespace TBS.DAL
{
    public class SettingRepository : GenericRepository<Setting>, ISettingRepository
    {
        public SettingRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
