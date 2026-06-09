using BookSoft.Domain.Entities;
using BookSoft.Domain.Enums;

namespace BookSoft.Domain.Discounts
{
    // alt det en rabat strategy skal bruge for at beregne rabatten
    public record DiscountContext(
        Patient Patient,
        AppointmentTypeEnum AppointmentType,
        decimal BasePrice,
        DateTime BookingDate,
        IReadOnlyList<Campaign> AktiveKampagner
    );
}
