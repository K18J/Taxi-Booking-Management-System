namespace TBS.DAL
{
    public class VehicleRepository : GenericRepository<Vehicle>, IVehicleRepository
    {
        public VehicleRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
