namespace TBS.DAL
{
    public class RatingRepository : GenericRepository<Rating>, IRatingRepository
    {
        public RatingRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
