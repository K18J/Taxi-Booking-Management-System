namespace TBS.DAL
{
    public class PaymentModeRepository : GenericRepository<PaymentMode>, IPaymentModeRepository
    {
        public PaymentModeRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
