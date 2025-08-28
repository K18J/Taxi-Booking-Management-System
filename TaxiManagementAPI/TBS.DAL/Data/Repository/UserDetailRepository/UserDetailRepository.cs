namespace TBS.DAL
{
    public class UserDetailRepository : GenericRepository<UserDetail>, IUserDetailRepository
    {
        public UserDetailRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
