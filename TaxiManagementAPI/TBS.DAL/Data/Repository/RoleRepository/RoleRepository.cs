namespace TBS.DAL
{
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
