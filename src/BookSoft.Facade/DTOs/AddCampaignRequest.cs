using BookSoft.Domain.Enums;

namespace BookSoft.Facade.DTOs
{
    public record AddCampaignRequest(
        string Name,
        DateTime StartDate,
        DateTime EndDate,
        decimal DiscountPercent,
        List<AppointmentTypeEnum> ValidFor
    );
}
