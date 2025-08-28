namespace TBS.DAL
{
    public interface IUnitOfWork
    {
        IAreaRepository Areas { get; }
        ICityRepository Cities { get; }
        IDriverRepository Drivers { get; }
        ILocationRepository Locations { get; }
        IPaymentModeRepository PaymentModes { get; }
        IPaymentRepository Payments { get; }
        IRatingRepository Ratings { get; }
        IRideRepository Rides { get; }
        IRoleRepository Roles { get; }
        ISettingRepository Settings { get; }
        ISettingTypeRepository SettingTypes { get; }
        IStateRepository States { get; }
        IStatusTypeRepository StatusTypes { get; }
        IStatusRepository Statuses { get; }
        IUserDetailRepository UserDetails { get; }
        IVehicleRepository Vehicles { get; }
        IDeclineRepository Declines { get; }
        int SaveChanges();
    }
}
