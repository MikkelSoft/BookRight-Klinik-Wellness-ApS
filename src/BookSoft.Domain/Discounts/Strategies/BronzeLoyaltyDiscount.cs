using BookSoft.Domain.Enums;

namespace BookSoft.Domain.Discounts.Strategier
{
    // 5% rabat til bronze kunder (købt for 3000+ kr de seneste 12 mdr)
    public class BronzeLoyaltyDiscount : IDiscountCalc
    {
        public DiscountResult? CalcDiscount(DiscountContext context)
        {
            if (context.Patient.CalcLoyaltyLevel(context.BookingDate) != LoyaltyLevelEnum.Bronze)
                return null;

            const decimal percent = 0.05m;
            return new DiscountResult("Bronze-loyalitet (5%)", percent, context.BasePrice * (1 - percent));
        }
    }
}
