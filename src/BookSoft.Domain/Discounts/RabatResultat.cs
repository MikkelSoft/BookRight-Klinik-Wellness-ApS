namespace BookSoft.Domain.Discounts
{
    // resultatet fra en enkelt strategy
    // DiscountService sammenligner alle results og tager den med laveste pris
    public record DiscountResult(
        string DiscountType,      // fx "Bronze-loyalitet (5%)"
        decimal DiscountProcent,  // fx 0.05
        decimal PriceAfterDiscount
    );
}
