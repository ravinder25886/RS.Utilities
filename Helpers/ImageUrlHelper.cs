using Microsoft.Extensions.Configuration;

namespace RS.Utilities.Helpers;
public static class ImageUrlHelper
{
    private static string? _baseUrl;

    // Call this during application startup
    public static void Initialize(IConfiguration configuration)
    {
        _baseUrl = configuration["AppSettings:BaseUrl"];
    }

    public static string SetFullImageUrl(string imageURL)
    {
        return string.IsNullOrEmpty(_baseUrl)
            ? throw new InvalidOperationException("ImageUrlHelper is not initialized. Call Initialize() at startup.")
            : string.IsNullOrEmpty(imageURL) ? "" : (imageURL = $"{_baseUrl.TrimEnd('/')}/{imageURL.TrimStart('/')}");
    }
}
