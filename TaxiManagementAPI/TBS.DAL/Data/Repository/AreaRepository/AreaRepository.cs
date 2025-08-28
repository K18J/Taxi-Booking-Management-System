namespace TBS.DAL
{
    public class AreaRepository : GenericRepository<Area>, IAreaRepository
    {
        public AreaRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
