using System.Collections.Generic;

namespace CartApp
{
    public interface ICartCalculator
    {
        CartCalculationResult Calculate(List<Item> items, string? coupon, bool isVip);
    }

    public class CartCalculationResult
    {
        public decimal Subtotal { get; set; }
        public decimal Discount { get; set; }
        public decimal Vat { get; set; }
        public decimal Shipping { get; set; }
        public decimal FragileSurcharge { get; set; }
        public decimal Total { get; set; }
    }
}