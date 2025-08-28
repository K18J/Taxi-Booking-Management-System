namespace TBS.DAL
{
    public class RideRepository : GenericRepository<Ride>, IRideRepository
    {
        public RideRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
