namespace TBS.DAL
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(TaxiDbContext taxiContext) : base(taxiContext)
        {
        }
    }
}
