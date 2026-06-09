namespace BookSoft.Domain.Discounts.Strategier
{
    // finder den bedste aktive kampagne for behandlingstypen og returnere rabatten
    public class CampaignDiscount : IDiscountCalc
    {
        public DiscountResult? CalcDiscount(DiscountContext context)
        {
            // find aktive kampagner der gælder for denne behandlingstype, tag den med højest rabat
            var bedsteKampagne = context.AktiveKampagner
                .Where(k => k.ErAktiv(context.BookingDate) && k.ValidForBehandling(context.AppointmentType))
                .OrderByDescending(k => k.DiscountPercent)
                .FirstOrDefault();

            if (bedsteKampagne is null)
                return null;

            decimal pris = context.BasePrice * (1 - bedsteKampagne.DiscountPercent);
            return new DiscountResult($"Kampagne: {bedsteKampagne.CampaignName} ({bedsteKampagne.DiscountPercent * 100:0}%)", bedsteKampagne.DiscountPercent, pris);
        }
    }
}
