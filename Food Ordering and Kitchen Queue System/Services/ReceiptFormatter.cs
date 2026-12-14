using System.Collections.Generic;
using System.Linq;
using System.Text;
using Food_Ordering_and_Kitchen_Queue_System.Helpers;
using Food_Ordering_and_Kitchen_Queue_System.Interfaces;
using Food_Ordering_and_Kitchen_Queue_System.Models;

namespace Food_Ordering_and_Kitchen_Queue_System.Services
{
    /// <summary>Writes the receipt as plain text, 32 characters wide like a receipt printer.</summary>
    public class ReceiptFormatter : IReceiptFormatter
    {
        private const int Width = 32;
        private const int AmountWidth = 10;

        public string Format(Receipt receipt, SystemSettings settings)
        {
            Order order = receipt.Order;
            Payment payment = receipt.Payment;
            var text = new StringBuilder();

            AddCentered(text, settings.StoreName.ToUpper());
            AddCentered(text, settings.StoreAddress);
            AddLine(text);
            text.AppendLine("Receipt: " + receipt.ReceiptNumber);
            text.AppendLine("Order  : " + order.OrderNumber + " " + order.Type.ToDisplay());
            AddWrapped(text, (order.Type == OrderType.DineIn ? "Table  : " : "Name   : ") + order.TableOrName, Width);
            AddWrapped(text, "Cashier: " + payment.ReceivedByName, Width);
            text.AppendLine("Date   : " + receipt.IssuedAt.ToDateTimeText());
            AddLine(text);

            foreach (OrderItem item in order.ActiveItems)
            {
                AddAmount(text, item.Quantity + " x " + item.ItemName, item.LineTotal);
                foreach (Modifier modifier in item.Modifiers)
                {
                    AddWrapped(text, "  + " + modifier.Name
                        + (modifier.ExtraPrice > 0 ? " " + modifier.ExtraPrice.ToString("N2") : string.Empty), Width);
                }
            }
            AddLine(text);

            OrderTotals totals = order.Totals;
            AddAmount(text, "Subtotal", totals.Subtotal);
            if (totals.Discount > 0)
            {
                AddAmount(text, order.Discount.Kind.ToDisplay() + " " + order.Discount.Rate.ToString("0.##") + "%", -totals.Discount);
            }
            if (totals.ServiceCharge > 0)
            {
                AddAmount(text, "Service charge", totals.ServiceCharge);
            }
            AddAmount(text, (order.Pricing.PricesIncludeTax ? "Tax included " : "Tax ")
                + order.Pricing.TaxRate.ToString("0.##") + "%", totals.Tax);
            AddAmount(text, "TOTAL", totals.Total);
            AddLine(text);

            AddAmount(text, payment.MethodName, payment.AmountTendered);
            if (!string.IsNullOrEmpty(payment.ReferenceNumber))
            {
                AddWrapped(text, "Ref: " + payment.ReferenceNumber, Width);
            }
            AddAmount(text, "Change", payment.Change);

            foreach (Refund refund in receipt.Refunds)
            {
                AddAmount(text, "REFUNDED", -refund.Amount);
                AddWrapped(text, "  " + refund.Reason, Width);
            }
            AddLine(text);
            AddCentered(text, settings.ReceiptFooter);
            return text.ToString();
        }

        private static void AddLine(StringBuilder text)
        {
            text.AppendLine(new string('-', Width));
        }

        private static void AddCentered(StringBuilder text, string value)
        {
            foreach (string line in value.Split('\n').SelectMany(part => Wrap(part.Trim(), Width)))
            {
                text.AppendLine(new string(' ', (Width - line.Length) / 2) + line);
            }
        }

        private static void AddWrapped(StringBuilder text, string value, int width)
        {
            foreach (string line in Wrap(value, width))
            {
                text.AppendLine(line);
            }
        }

        private static void AddAmount(StringBuilder text, string label, decimal amount)
        {
            List<string> lines = Wrap(label, Width - AmountWidth).ToList();
            text.AppendLine(lines[0].PadRight(Width - AmountWidth) + amount.ToString("N2").PadLeft(AmountWidth));
            foreach (string line in lines.Skip(1))
            {
                text.AppendLine("    " + line);
            }
        }

        private static IEnumerable<string> Wrap(string value, int width)
        {
            while (value.Length > width)
            {
                int space = value.LastIndexOf(' ', width);
                int cut = space > 0 && value.Substring(0, space).Trim().Length > 0 ? space : width;
                yield return value.Substring(0, cut);
                value = value.Substring(cut).TrimStart();
            }
            if (value.Length > 0)
            {
                yield return value;
            }
        }
    }
}
