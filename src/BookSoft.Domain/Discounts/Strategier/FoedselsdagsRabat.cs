namespace BookSoft.Domain.Discounts.Strategier
{
    // 25% rabat i patientens fødselsdagsmåned
    public class BirthdayDiscount : IDiscountCalc
    {
        public DiscountResult? CalculateDiscount(DiscountContext context)
        {
            if (!context.Patient.HarFoedselsdag(context.BookingDato))
                return null;

            const decimal procent = 0.25m;
            return new DiscountResult("Fødselsdagsmåned (25%)", procent, context.BasicPrice * (1 - procent));
        }
    }
}
