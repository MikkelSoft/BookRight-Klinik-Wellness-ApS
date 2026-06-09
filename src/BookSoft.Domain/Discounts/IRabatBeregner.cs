namespace BookSoft.Domain.Discounts
{
    // strategy interface - hver rabattype implementerer denne
    // DiscountService kalder alle og vælger den bedste
    public interface IDiscountCalc
    {
        // returnere null hvis strategien ikke er relevant for denne patient/booking
        DiscountResult? CalculateDiscount(DiscountContext context);
    }
}
