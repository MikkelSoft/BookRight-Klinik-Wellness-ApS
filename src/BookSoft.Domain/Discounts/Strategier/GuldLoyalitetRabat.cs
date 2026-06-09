using BookSoft.Domain.Enums;

namespace BookSoft.Domain.Discounts.Strategier
{
    // 15% rabat til guld kunder (købt for 25000+ kr de seneste 12 mdr)
    public class GoldLoyaltyDiscount : IDiscountCalc
    {
        public DiscountResult? CalculateDiscount(DiscountContext context)
        {
            if (context.Patient.BeregnLoyalitetsNiveau(context.BookingDato) != LoyaltyLevelEnum.Gold)
                return null;

            const decimal procent = 0.15m;
            return new DiscountResult("Guld-loyalitet (15%)", procent, context.BasicPrice * (1 - procent));
        }
    }
}
