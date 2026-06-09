using BookSoft.Domain.Enums;

namespace BookSoft.Domain.Discounts.Strategier
{
    // 10% rabat til sølv kunder (købt for 10000+ kr de seneste 12 mdr)
    public class SilverLoyaltyDiscount : IDiscountCalc
    {
        public DiscountResult? CalculateDiscount(DiscountContext context)
        {
            if (context.Patient.BeregnLoyalitetsNiveau(context.BookingDato) != LoyaltyLevelEnum.Silver)
                return null;

            const decimal procent = 0.10m;
            return new DiscountResult("Sølv-loyalitet (10%)", procent, context.BasicPrice * (1 - procent));
        }
    }
}
