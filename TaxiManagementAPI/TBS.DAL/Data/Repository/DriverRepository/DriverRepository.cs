namespace TBS.DAL
{
    public class DriverRepository : GenericRepository<Driver>, IDriverRepository
    {
        public DriverRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
