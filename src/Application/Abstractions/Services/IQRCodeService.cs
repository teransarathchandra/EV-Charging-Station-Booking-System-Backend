namespace Application.Abstractions.Services;

public interface IQRCodeService
{
    Task<string> GenerateQRCodeAsync(string data);
}