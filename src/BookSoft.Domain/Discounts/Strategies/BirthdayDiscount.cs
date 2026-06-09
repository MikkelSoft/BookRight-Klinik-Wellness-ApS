namespace BookSoft.Domain.Discounts.Strategier
{
    // 25% rabat i patientens fødselsdagsmåned
    public class BirthdayDiscount : IDiscountCalc
    {
        public DiscountResult? CalcDiscount(DiscountContext context)
        {
            if (!context.Patient.HasBirthday(context.BookingDate))
                return null;

            const decimal percent = 0.25m;
            return new DiscountResult("Fødselsdagsmåned (25%)", percent, context.BasePrice * (1 - percent));
        }
    }
}
