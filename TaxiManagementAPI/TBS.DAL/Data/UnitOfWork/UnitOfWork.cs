namespace TBS.DAL
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TaxiDbContext _taxiContext;

        public UnitOfWork()
        {
            _taxiContext = new TaxiDbContext();
            Areas = new AreaRepository(_taxiContext);
            Cities = new CityRepository(_taxiContext);
            Drivers = new DriverRepository(_taxiContext);
            Locations = new LocationRepository(_taxiContext);
            Payments = new PaymentRepository(_taxiContext);
            PaymentModes = new PaymentModeRepository(_taxiContext);
            Ratings = new RatingRepository(_taxiContext);
            Rides = new RideRepository(_taxiContext);
            Roles = new RoleRepository(_taxiContext);
            Settings = new SettingRepository(_taxiContext);
            SettingTypes = new SettingTypeRepository(_taxiContext);
            States = new StateRepository(_taxiContext);
            StatusTypes = new StatusTypeRepository(_taxiContext);
            Statuses = new StatusRepository(_taxiContext);
            UserDetails = new UserDetailRepository(_taxiContext);
            Vehicles = new VehicleRepository(_taxiContext);
            Declines = new DeclineRepository(_taxiContext);
        }

        public IAreaRepository Areas { get; }
        public ICityRepository Cities { get; }
        public IDriverRepository Drivers { get; }
        public ILocationRepository Locations { get; }
        public IPaymentRepository Payments { get; }
        public IPaymentModeRepository PaymentModes { get; }
        public IRatingRepository Ratings { get; }
        public IRideRepository Rides { get; }
        public IRoleRepository Roles { get; }
        public ISettingRepository Settings { get; }
        public ISettingTypeRepository SettingTypes { get; }
        public IStateRepository States { get; }
        public IStatusTypeRepository StatusTypes { get; }
        public IStatusRepository Statuses { get; }
        public IUserDetailRepository UserDetails { get; }
        public IVehicleRepository Vehicles { get; }
        public IDeclineRepository Declines { get; }

        public int SaveChanges()
        {
            return _taxiContext.SaveChanges();
        }
    }
}