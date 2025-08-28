namespace TBS.DAL
{
    public class StateRepository : GenericRepository<State>, IStateRepository
    {
        public StateRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
