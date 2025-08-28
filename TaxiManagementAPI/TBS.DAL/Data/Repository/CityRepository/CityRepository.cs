namespace TBS.DAL
{
    public class CityRepository : GenericRepository<City>, ICityRepository
    {
        public CityRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
