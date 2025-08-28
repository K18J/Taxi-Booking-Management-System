namespace TBS.DAL
{
    public class DeclineRepository : GenericRepository<Decline>, IDeclineRepository
    {
        public DeclineRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
