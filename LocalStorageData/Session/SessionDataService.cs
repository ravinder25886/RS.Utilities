using Microsoft.AspNetCore.Http;
using System.Text;

namespace RS.Utilities.LocalStorageData.Session;

public class SessionDataService(IHttpContextAccessor httpContextAccessor) : ISessionDataService
{
    private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

    public void SaveDataAsync(string key, string data)
    {
        if (string.IsNullOrEmpty(key))
        {
            throw new ArgumentNullException(nameof(key));
        }
        if (string.IsNullOrEmpty(data)) {
            throw new ArgumentNullException(nameof(data));
        }
        _httpContextAccessor.HttpContext!.Session.SetString(key, data);
    }

    public string  GetDataAsync(string key)
    {
        if (string.IsNullOrEmpty(key)) {
            throw new ArgumentNullException(nameof(key));   
           }
        string value = _httpContextAccessor.HttpContext!.Session.GetString(key);
        return value;
    }

    public void DeleteDataAsync(string key)
    {
        if(string.IsNullOrEmpty(key)) {
            throw new ArgumentNullException(nameof(key));
        }
        _httpContextAccessor.HttpContext!.Session.Remove(key);
    }
}
