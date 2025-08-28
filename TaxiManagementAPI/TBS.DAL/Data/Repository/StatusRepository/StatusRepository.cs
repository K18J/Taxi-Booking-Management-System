namespace TBS.DAL
{
    public class StatusRepository : GenericRepository<Status>, IStatusRepository
    {
        public StatusRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
