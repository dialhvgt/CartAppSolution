using System;
using System.Collections.Generic;
using System.Text;

namespace CartApp
{
    public class CartPriceCalculator
    {
        private readonly ILogger _logger;
        private readonly IReceiptPrinter _receiptPrinter;
        private readonly IEmailSender _emailSender;
        private readonly ICartCalculator _cartCalculator;

        public CartPriceCalculator(ILogger logger, IReceiptPrinter receiptPrinter, IEmailSender emailSender, ICartCalculator cartCalculator)
        {
            _logger = logger;
            _receiptPrinter = receiptPrinter;
            _emailSender = emailSender;
            _cartCalculator = cartCalculator;
        }

        public CartPriceCalculator() 
            : this(new ConsoleLogger(), new ReceiptPrinter(), new EmailSender(), new CartCalculator())
        {
        }

        public decimal CalculateTotal(List<Item> items, string? coupon, bool isVip, bool emailReceipt)
        {
            _logger.Info("Inicio de cálculo de carrito.");

            if (items == null || items.Count == 0)
            {
                _logger.Info("Carrito vacío: total = 0.");
                return 0m;
            }

            var result = _cartCalculator.Calculate(items, coupon, isVip);

            _receiptPrinter.Print(items, result.Subtotal, result.Discount, result.Vat, result.Shipping, result.FragileSurcharge, result.Total);

            if (emailReceipt)
            {
                string body = BuildEmailBody(items, result.Subtotal, result.Discount, result.Vat, result.Shipping, result.FragileSurcharge, result.Total);
                _emailSender.Send(StaticConfig.ReceiptEmailTo, StaticConfig.ReceiptEmailSubject, body);
            }

            _logger.Info($"Fin de cálculo. Total: Q{result.Total:F2}");
            return result.Total;
        }

        private string BuildEmailBody(List<Item> items, decimal subtotal, decimal discount, decimal vat, decimal shipping, decimal fragile, decimal total)
        {
            StringBuilder lines = new StringBuilder();
            lines.AppendLine("RECIBO DE COMPRA");
            foreach (Item it in items)
            {
                lines.AppendLine($"- {it.Name}  Q{it.Price:F2} {(it.IsFragile ? "(Frágil)" : "")}");
            }
            lines.AppendLine($"Subtotal: Q{subtotal:F2}");
            lines.AppendLine($"Descuento: -Q{discount:F2}");
            lines.AppendLine($"IVA: Q{vat:F2}");
            lines.AppendLine($"Envío: Q{shipping:F2}");
            lines.AppendLine($"Recargo frágil: Q{fragile:F2}");
            lines.AppendLine($"TOTAL: Q{total:F2}");
            return lines.ToString();
        }
    }
}