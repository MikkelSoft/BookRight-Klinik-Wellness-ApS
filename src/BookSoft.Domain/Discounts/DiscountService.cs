using BookSoft.Domain.Discounts.Strategier;

namespace BookSoft.Domain.Discounts
{
    // kører alle rabat strategies og returnere den bedste (laveste pris)
    // bruger Parallel.ForEach fordi beregningerne er cpu-bound og uafhængige af hinanden
    public class DiscountService
    {
        private readonly IReadOnlyList<IDiscountCalc> _strategies;

        public DiscountService(IEnumerable<IDiscountCalc> strategies)
        {
            _strategies = strategies.ToList();
        }

        public (decimal EndeligPris, string? AnvendtRabatType) BeregnBedsteRabat(DiscountContext context)
        {
            var results = new System.Collections.Concurrent.ConcurrentBag<DiscountResult>();

            // kører alle strategies parallelt - trådsikker fordi vi bruger ConcurrentBag
            Parallel.ForEach(_strategies, strategy =>
            {
                var result = strategy.CalculateDiscount(context);
                if (result is not null)
                    results.Add(result);
            });

            // tag den strategy der giver den laveste pris
            var bestPrice = results.OrderBy(r => r.PriceAfterDiscount).FirstOrDefault();

            return bestPrice is null
                ? (context.BasicPrice, null)
                : (bestPrice.PriceAfterDiscount, bestPrice.DiscountType);
        }
    }
}
