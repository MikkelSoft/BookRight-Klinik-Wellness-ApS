using BookSoft.Domain.Enums;

namespace BookSoft.Domain.Entities
{
    // En tidsbegrænset kampagne der giver rabat på udvalgte behandlingstyper.
    // Eksempel: "Forårskampagne: 20% på massage i april".
    // Kampagner oprettes af administrationen og bruges af CampaignDiscount-strategien.
    public class Campaign : AggregateRoot
    {
        public string CampaignName { get; private set; } = null!;
        public DateTime StartDate { get; private set; }
        public DateTime EndDate { get; private set; }

        //Rabatprocent som decimaltal — f.eks. 0.20 for 20%.
        public decimal DiscountProcent { get; private set; }
        public virtual List<Transaction> Transactions { get; private set; } = new();

		// Hvilke behandlingstyper kampagnen gælder for.
		// Gemt som en primitiv samling i EF Core (separat tabel).
		// Tom liste = gælder for alle behandlingstyper.
		public List<AppointmentTypeEnum> ValidFor { get; private set; } = new();

        // Krævet af EF Core
        private Campaign() { }

        public Campaign(string campaignName, DateTime startDate, DateTime endDate, decimal rabatProcent, List<AppointmentTypeEnum> gælderFor)
        {
            CampaignName = campaignName;
            StartDate = startDate;
            EndDate = endDate;
            DiscountProcent = rabatProcent;
            ValidFor = gælderFor;
        }

        /// <summary>Returnerer true hvis kampagnen er aktiv på den givne dato.</summary>
        public bool ErAktiv(DateTime date) =>
            date.Date >= StartDate.Date && date.Date <= EndDate.Date;

        /// <summary>
        /// Returnerer true hvis kampagnen gælder for den givne behandlingstype.
        /// Hvis ValidFor er tom gælder den for alle behandlingstyper.
        /// </summary>
        public bool ValidForBehandling(AppointmentTypeEnum type) =>
            !ValidFor.Any() || ValidFor.Contains(type);
    }
}
