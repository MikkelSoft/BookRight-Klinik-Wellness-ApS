namespace BookSoft.Facade.DTOs
{
    public record CampaignDto(
        Guid Id,
        string Name,
        DateTime StartDato,
        DateTime EndDate,
        decimal DiscountProcent,   // 0.20 = 20%
        List<string> ValidFor      // empty = gælder alle behandlingstyper
    );
}
