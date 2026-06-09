namespace BookSoft.Facade.DTOs
{
    public record CampaignDto(
        Guid Id,
        string Name,
        DateTime StartDate,
        DateTime EndDate,
        decimal DiscountPercent,   // 0.20 = 20%
        List<string> ValidFor      // empty = gælder alle behandlingstyper
    );
}
