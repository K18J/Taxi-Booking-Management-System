namespace TBS.DAL
{
    public class LocationRepository : GenericRepository<Location>, ILocationRepository
    {
        public LocationRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
