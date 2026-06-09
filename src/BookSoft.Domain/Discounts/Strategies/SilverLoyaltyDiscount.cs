using BookSoft.Domain.Enums;

namespace BookSoft.Domain.Discounts.Strategier
{
    // 10% rabat til sølv kunder (købt for 10000+ kr de seneste 12 mdr)
    public class SilverLoyaltyDiscount : IDiscountCalc
    {
        public DiscountResult? CalcDiscount(DiscountContext context)
        {
            if (context.Patient.CalcLoyaltyLevel(context.BookingDate) != LoyaltyLevelEnum.Silver)
                return null;

            const decimal percent = 0.10m;
            return new DiscountResult("Sølv-loyalitet (10%)", percent, context.BasePrice * (1 - percent));
        }
    }
}
