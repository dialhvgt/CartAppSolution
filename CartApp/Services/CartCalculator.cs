using System;
using System.Collections.Generic;

namespace CartApp
{
    public class CartCalculator : ICartCalculator
    {
        public CartCalculationResult Calculate(List<Item> items, string? coupon, bool isVip)
        {
            if (items == null || items.Count == 0)
            {
                return new CartCalculationResult();
            }

            foreach (Item it in items)
            {
                if (it.Price < 0)
                {
                    throw new ArgumentException($"Negative price for item: {it.Name}");
                }
            }

            decimal subtotal = 0m;
            foreach (Item it in items)
            {
                subtotal += it.Price;
            }

            decimal discount = 0m;
            if (!string.IsNullOrWhiteSpace(coupon) && coupon.Trim().ToUpperInvariant() == "PROMO10")
            {
                discount += subtotal * StaticConfig.Promo10DiscountRate;
            }
            if (isVip)
            {
                discount += subtotal * StaticConfig.VipExtraDiscountRate;
            }

            decimal discountedSubtotal = subtotal - discount;

            decimal shipping = subtotal < StaticConfig.ShippingThreshold 
                ? StaticConfig.ShippingBelowFee 
                : StaticConfig.ShippingAboveOrEqualFee;

            bool anyFragile = false;
            foreach (Item it in items)
            {
                if (it.IsFragile)
                {
                    anyFragile = true;
                    break;
                }
            }
            decimal fragileSurcharge = anyFragile ? StaticConfig.FragileSurcharge : 0m;

            decimal vat = Math.Round(discountedSubtotal * StaticConfig.VatRate, 2, MidpointRounding.AwayFromZero);
            decimal total = discountedSubtotal + shipping + fragileSurcharge + vat;

            return new CartCalculationResult
            {
                Subtotal = subtotal,
                Discount = discount,
                Vat = vat,
                Shipping = shipping,
                FragileSurcharge = fragileSurcharge,
                Total = total
            };
        }
    }
}