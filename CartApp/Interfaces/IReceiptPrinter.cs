using System.Collections.Generic;

namespace CartApp
{
    public interface IReceiptPrinter
    {
        void Print(List<Item> items, decimal subtotal, decimal discount, decimal vat, decimal shipping, decimal fragile, decimal total);
    }
}