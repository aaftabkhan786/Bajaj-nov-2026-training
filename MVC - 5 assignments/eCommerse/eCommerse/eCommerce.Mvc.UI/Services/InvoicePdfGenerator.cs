using System.Globalization;
using System.Text;
using eCommerce.Domain;

namespace eCommerce.Mvc.UI.Services;

public static class InvoicePdfGenerator
{
    public static byte[] Create(PaymentOrder order)
    {
        var rows = order.Items.Select(item =>
            $"{item.ProductName} | Size {item.Size} | Qty {item.Quantity} | INR {item.LineTotal.ToString("N2", CultureInfo.InvariantCulture)}")
            .ToList();
        var pages = rows.Chunk(35).ToArray();
        var pageContents = new List<byte[]>(pages.Length);

        for (var pageIndex = 0; pageIndex < pages.Length; pageIndex++)
        {
            var content = new StringBuilder();
            DrawText(content, 50, 785, "INVOICE", 20);
            DrawText(content, 50, 758, $"Invoice: INV-{order.PaymentOrderId:D6}");
            DrawText(content, 50, 741, $"Date: {order.PaidAtUtc?.ToString("yyyy-MM-dd HH:mm 'UTC'", CultureInfo.InvariantCulture) ?? "-"}");
            DrawText(content, 50, 714, $"Customer: {order.CustomerName}");
            DrawText(content, 50, 697, $"Email: {order.CustomerEmail ?? "-"}");
            DrawText(content, 50, 680, $"Address: {order.CustomerAddress}");
            DrawText(content, 50, 649, "Items");
            DrawText(content, 50, 632, "Product | Size | Qty | Line total");
            content.Append("50 625 m 545 625 l S\n");

            var y = 606;
            foreach (var row in pages[pageIndex])
            {
                DrawText(content, 50, y, row, 9);
                y -= 15;
            }

            if (pageIndex == pages.Length - 1)
            {
                content.Append($"50 {y - 2} m 545 {y - 2} l S\n");
                DrawText(content, 50, y - 22, $"Total paid: INR {order.Amount.ToString("N2", CultureInfo.InvariantCulture)}", 12);
                DrawText(content, 50, y - 48, $"Razorpay payment: {order.ProviderPaymentId ?? "-"}");
                DrawText(content, 50, y - 75, "Thank you for your order.");
            }

            pageContents.Add(Encoding.ASCII.GetBytes(content.ToString()));
        }

        return BuildPdf(pageContents);
    }

    private static void DrawText(StringBuilder content, int x, int y, string value, int fontSize = 10)
    {
        var safeText = new string(value.Select(character => character is >= ' ' and <= '~' ? character : '?').ToArray())
            .Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("(", "\\(", StringComparison.Ordinal)
            .Replace(")", "\\)", StringComparison.Ordinal);
        content.Append($"BT /F1 {fontSize} Tf {x} {y} Td ({safeText}) Tj ET\n");
    }

    private static byte[] BuildPdf(IReadOnlyList<byte[]> pageContents)
    {
        var objects = new List<byte[]>
        {
            Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>"),
            Encoding.ASCII.GetBytes($"<< /Type /Pages /Kids [{string.Join(" ", Enumerable.Range(0, pageContents.Count).Select(index => $"{4 + index * 2} 0 R"))}] /Count {pageContents.Count} >>"),
            Encoding.ASCII.GetBytes("<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>")
        };

        for (var index = 0; index < pageContents.Count; index++)
        {
            var pageObjectId = 4 + index * 2;
            var streamObjectId = pageObjectId + 1;
            objects.Add(Encoding.ASCII.GetBytes($"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {streamObjectId} 0 R >>"));
            var stream = pageContents[index];
            var streamHeader = Encoding.ASCII.GetBytes($"<< /Length {stream.Length} >>\nstream\n");
            var streamFooter = Encoding.ASCII.GetBytes("\nendstream");
            objects.Add(streamHeader.Concat(stream).Concat(streamFooter).ToArray());
        }

        using var output = new MemoryStream();
        WriteAscii(output, "%PDF-1.4\n");
        var offsets = new List<long> { 0 };
        for (var index = 0; index < objects.Count; index++)
        {
            offsets.Add(output.Position);
            WriteAscii(output, $"{index + 1} 0 obj\n");
            output.Write(objects[index]);
            WriteAscii(output, "\nendobj\n");
        }

        var xrefOffset = output.Position;
        WriteAscii(output, $"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets.Skip(1))
        {
            WriteAscii(output, $"{offset:D10} 00000 n \n");
        }

        WriteAscii(output, $"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefOffset}\n%%EOF");
        return output.ToArray();
    }

    private static void WriteAscii(Stream output, string value) => output.Write(Encoding.ASCII.GetBytes(value));
}
