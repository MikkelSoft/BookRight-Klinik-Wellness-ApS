using BookSoft.Domain.Enums;

namespace BookSoft.Domain.Discounts.Strategier
{
    // 15% rabat til guld kunder (købt for 25000+ kr de seneste 12 mdr)
    public class GoldLoyaltyDiscount : IDiscountCalc
    {
        public DiscountResult? CalcDiscount(DiscountContext context)
        {
            if (context.Patient.CalcLoyaltyLevel(context.BookingDate) != LoyaltyLevelEnum.Gold)
                return null;

            const decimal percent = 0.15m;
            return new DiscountResult("Guld-loyalitet (15%)", percent, context.BasePrice * (1 - percent));
        }
    }
}
