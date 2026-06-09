namespace BookSoft.Domain.Discounts.Strategier
{
    // finder den bedste aktive kampagne for behandlingstypen og returnere rabatten
    public class CampaignDiscount : IDiscountCalc
    {
        public DiscountResult? CalculateDiscount(DiscountContext context)
        {
            // find aktive kampagner der gælder for denne behandlingstype, tag den med højest rabat
            var bedsteKampagne = context.AktiveKampagner
                .Where(k => k.ErAktiv(context.BookingDato) && k.ValidForBehandling(context.BehandlingsType))
                .OrderByDescending(k => k.DiscountProcent)
                .FirstOrDefault();

            if (bedsteKampagne is null)
                return null;

            decimal pris = context.BasicPrice * (1 - bedsteKampagne.DiscountProcent);
            return new DiscountResult($"Kampagne: {bedsteKampagne.CampaignName} ({bedsteKampagne.DiscountProcent * 100:0}%)", bedsteKampagne.DiscountProcent, pris);
        }
    }
}
