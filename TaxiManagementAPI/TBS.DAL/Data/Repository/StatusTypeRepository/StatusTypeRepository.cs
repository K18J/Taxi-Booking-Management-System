namespace TBS.DAL
{
    public class StatusTypeRepository : GenericRepository<StatusType>, IStatusTypeRepository
    {
        public StatusTypeRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
