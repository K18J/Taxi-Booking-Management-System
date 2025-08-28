namespace TBS.Logic
{
    public interface ILocationService
    {
        Task<(double Latitude, double Longitude)> GetLatLngAsync(string address);
    }
}