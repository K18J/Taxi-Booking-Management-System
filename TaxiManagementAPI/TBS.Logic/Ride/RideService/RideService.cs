using System.Text;
using TBS.API;
using TBS.DAL;

namespace TBS.Logic
{
    public class RideService : IRideService
    {
        private readonly IUnitOfWork _unitOfWork;
        public RideService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public string RandomString()
        {
            StringBuilder str_build = new StringBuilder();
            char letter;
            Random random = new Random();
            for (int i = 0; i < 4; i++)
            {
                double flt = random.NextDouble();
                int shift = Convert.ToInt32(Math.Floor(25 * flt));
                letter = Convert.ToChar(shift + 65);
                str_build.Append(letter);
            }
            return str_build.ToString();
        }

        public async Task<int> SuitableDriver(Ride ride, VehicleRequest vehicleType)
        {
            var vehicleList = await _unitOfWork.Vehicles.FindList(vehicle => vehicle.VehicleType == vehicleType.VehicleType);
            var driverList = new List<int?>();
            foreach (var driverVehicle in vehicleList)
            {
                var driverIds = await _unitOfWork.Drivers.Find(d => d.VehicleId == driverVehicle.Id && d.IsAvailable == true);
                if (driverIds == null) continue;
                int distance = (int)await Difference(driverIds, ride);
                int rating = await DriverWithRating(driverIds);
                if (distance < 10 || rating >= 0)
                    driverList.Add(driverIds.DriverId);
            }

            var declineDrivers = await _unitOfWork.Declines.FindList(r => r.RideId == ride.Id);

            if (declineDrivers == null)
            {
                var suitableDriver = driverList.FirstOrDefault();
                var driversId = await _unitOfWork.Drivers.Find(d => d.DriverId == suitableDriver);
                driversId.IsAvailable = false;
                return (int)suitableDriver;
            }
            var tempList = driverList.ToList();

            foreach (var d in driverList)
            {
                foreach (var r in declineDrivers)
                {
                    if (r.DriverId == d)
                    {
                        tempList.Remove(d);
                        continue;
                    }
                }
            }

            var driverId = tempList.FirstOrDefault();
            var driver = await _unitOfWork.Drivers.Find(d => d.DriverId == driverId);
            if (driver == null)
                return 0;
            driver.IsAvailable = false;
            return (int)driverId;

        }

        public async Task<int> DriverWithRating(Driver driver)
        {
            int? sum = 0;
            var rideList = await _unitOfWork.Rides.FindList(ride => ride.DriverId == driver.Id);
            if (rideList == null||rideList.Count==0) return 0;
            int rideCount = rideList.Count;
            foreach (var ride in rideList)
            {
                var rating = await _unitOfWork.Ratings.Find(rating => rating.RideId == ride.Id);
                if (rating == null) continue;
                sum += (int)rating.DriverRating;
            }
            int averageRating = (int)(sum)/rideCount;
            return averageRating;
        }

        public double ToRadians(double angleIn10thofaDegree)
        {
            return angleIn10thofaDegree * Math.PI / 180;
        }

        public decimal CalculateDistance(decimal lat1, decimal lat2, decimal lon1, decimal lon2)
        {
            lon1 = (decimal)ToRadians(decimal.ToDouble(lon1));
            lon2 = (decimal)ToRadians(decimal.ToDouble(lon2));
            lat1 = (decimal)ToRadians(decimal.ToDouble(lat1));
            lat2 = (decimal)ToRadians(decimal.ToDouble(lat2));

            double dlon = decimal.ToDouble(lon2) - decimal.ToDouble(lon1);
            double dlat = decimal.ToDouble(lat2) - decimal.ToDouble(lat1);

            double a = Math.Pow(Math.Sin(dlat / 2), 2) +
                       Math.Cos(decimal.ToDouble(lat1)) * Math.Cos(decimal.ToDouble(lat2)) *
                       Math.Pow(Math.Sin(dlon / 2), 2);

            double c = 2 * Math.Asin(Math.Sqrt(a));

            double r = 6371;

            return (decimal)(c * r);
        }

        public async Task<decimal> Difference(Driver driver, Ride ride)
        {
            var presentDriver = await _unitOfWork.Drivers.Find(d => d.Id == driver.Id);
            var driverCurrentLocation = await _unitOfWork.Locations.Find(l => l.Id == presentDriver.CurrentLocationId);

            decimal driverLatitude = driverCurrentLocation.Latitude;
            decimal driverLongitude = driverCurrentLocation.Longitude;

            var userPickupLocation = await _unitOfWork.Locations.Find(l => l.Id == ride.PickUpId);

            decimal userLatitude = userPickupLocation.Latitude;
            decimal userLongitude = userPickupLocation.Longitude;

            decimal result = CalculateDistance(driverLatitude, userLatitude, driverLongitude, userLongitude);
            return result;
        }

        public async Task<int> CalculateRidePayment(decimal distance)
        {
            var settingType = await _unitOfWork.SettingTypes.Find(s => s.Name == "Ride");

            var setting = await _unitOfWork.Settings.Find(s => s.Name == "Distance" && s.SettingTypeId == settingType.Id);

            int amount = (int)(distance * setting.Factor * setting.Charge);

            return amount;
        }
    }
}