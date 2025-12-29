using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

using RS.Utilities.Helpers;

namespace RS.Utilities.LocalStorageData.Cookie;


public class CookieDataService(
    IHttpContextAccessor httpContextAccessor,
    IOptions<MainSettings> mainSettings) : ICookieDataService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
    private readonly MainSettings _mainSettings = mainSettings.Value;

    public void DeleteDataAsync(string key)
    {
        try
        {
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete(key);
        }
        catch { }
    }

    public string GetDataAsync(string key, bool isEncrypted)
    {
        try
        {
            string? cookieValue = _httpContextAccessor.HttpContext?.Request.Cookies[key];

            if (string.IsNullOrEmpty(cookieValue))
            {
                return string.Empty;
            }

            // Deserialize cookie → CookieItem
            var cookieItem = System.Text.Json.JsonSerializer.Deserialize<CookieItem>(cookieValue);

            if (cookieItem == null || cookieItem.ExpiryDateTime < DateTime.UtcNow)
            {
                DeleteDataAsync(key); // expired → remove
                return string.Empty;
            }

            if (isEncrypted && !string.IsNullOrEmpty(cookieItem.Data))
            {
                string decrypted = EncryptionDecryption.DecryptString(
                    _mainSettings.Local_EncryptionDecryption_Key,
                    cookieItem.Data);

                return decrypted;
            }

#pragma warning disable CS8603 // Possible null reference return.
            return cookieItem.Data;
#pragma warning restore CS8603 // Possible null reference return.
        }
        catch
        {
            return string.Empty;
        }
    }

    public void SaveDataAsync(string key, string data, bool isEncrypted, TimeSpan timeSpan)
    {
        try
        {
            if (isEncrypted)
            {
                data = EncryptionDecryption.EncryptString(
                    _mainSettings.Local_EncryptionDecryption_Key,
                    data);
            }

            CookieItem cookieItem = new CookieItem
            {
                Data = data,
                ExpiryDateTime = DateTime.UtcNow.Add(timeSpan)
            };

            // Serialize the cookie object
            string json = System.Text.Json.JsonSerializer.Serialize(cookieItem);

            CookieOptions cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = cookieItem.ExpiryDateTime
            };

            _httpContextAccessor.HttpContext?.Response.Cookies.Append(key, json, cookieOptions);
        }
        catch { }
    }
}

public class CookieItem
{
    public string? Data { get; set; }
    public DateTime? ExpiryDateTime { get; set; }
}
