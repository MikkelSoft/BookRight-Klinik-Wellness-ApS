using BookSoft.Domain.Enums;

namespace BookSoft.Domain.Discounts.Strategier
{
    // 5% rabat til bronze kunder (købt for 3000+ kr de seneste 12 mdr)
    public class BronzeLoyaltyDiscount : IDiscountCalc
    {
        public DiscountResult? CalculateDiscount(DiscountContext context)
        {
            if (context.Patient.BeregnLoyalitetsNiveau(context.BookingDato) != LoyaltyLevelEnum.Bronze)
                return null;

            const decimal procent = 0.05m;
            return new DiscountResult("Bronze-loyalitet (5%)", procent, context.BasicPrice * (1 - procent));
        }
    }
}
