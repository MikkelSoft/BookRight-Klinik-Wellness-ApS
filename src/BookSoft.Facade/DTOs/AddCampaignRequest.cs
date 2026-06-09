using BookSoft.Domain.Enums;

namespace BookSoft.Facade.DTOs
{
    public record AddCampaignRequest(
        string Name,
        DateTime StartDato,
        DateTime EndDate,
        decimal DiscountProcent,
        List<AppointmentTypeEnum> ValidFor
    );
}
