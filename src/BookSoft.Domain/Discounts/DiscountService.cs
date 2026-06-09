using BookSoft.Domain.Discounts.Strategier;

namespace BookSoft.Domain.Discounts
{
    // kører alle rabat strategies og returnere den bedste (laveste price)
    // bruger Parallel.ForEach fordi beregningerne er cpu-bound og uafhængige af hinanden
    public class DiscountService
    {
        private readonly IReadOnlyList<IDiscountCalc> _strategies;

        public DiscountService(IEnumerable<IDiscountCalc> strategies)
        {
            _strategies = strategies.ToList();
        }

        public (decimal FinalPrice, string? UsedDiscountType) CalcBestDiscount(DiscountContext context)
        {
            var results = new System.Collections.Concurrent.ConcurrentBag<DiscountResult>();

            // kører alle strategies parallelt - trådsikker fordi vi bruger ConcurrentBag
            Parallel.ForEach(_strategies, strategy =>
            {
                var result = strategy.CalcDiscount(context);
                if (result is not null)
                    results.Add(result);
            });

            // tag den strategy der giver den laveste price
            var bestPrice = results.OrderBy(r => r.PriceAfterDiscount).FirstOrDefault();

            return bestPrice is null
                ? (context.BasePrice, null)
                : (bestPrice.PriceAfterDiscount, bestPrice.DiscountType);
        }
    }
}
