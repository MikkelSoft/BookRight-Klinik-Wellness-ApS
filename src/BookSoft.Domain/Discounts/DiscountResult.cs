namespace BookSoft.Domain.Discounts
{
    // resultatet fra en enkelt strategy
    // DiscountService sammenligner alle results og tager den med laveste price
    public record DiscountResult(
        string DiscountType,      // fx "Bronze-loyalitet (5%)"
        decimal DiscountPercent,  // fx 0.05
        decimal PriceAfterDiscount
    );
}
