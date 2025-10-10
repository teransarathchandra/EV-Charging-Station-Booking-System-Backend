using Application.Abstractions.Services;
using System.Text;

namespace Infrastructure.Services;

// Generates a QR code asynchronously from the provided data string.

internal sealed class QRCodeService : IQRCodeService
{
    public Task<string> GenerateQRCodeAsync(string data)
    {
        // For now, we'll generate a simple base64 encoded string
        // In a real implementation, you would use a QR code library like QRCoder
        // Example: var qrGenerator = new QRCodeGenerator();
        //          var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
        //          var qrCode = new Base64QRCode(qrCodeData);
        //          return qrCode.GetGraphic(20);
        
        string qrCodeData = $"QR_CODE_FOR_{data}_{DateTime.UtcNow:yyyyMMddHHmmss}";
        string base64QRCode = Convert.ToBase64String(Encoding.UTF8.GetBytes(qrCodeData));
        
        return Task.FromResult(base64QRCode);
    }
}