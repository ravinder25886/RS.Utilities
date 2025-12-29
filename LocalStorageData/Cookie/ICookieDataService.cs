namespace RS.Utilities.LocalStorageData.Cookie;

public interface ICookieDataService
{
   public void SaveDataAsync(string key, string data, bool isEncrypted, TimeSpan timeSpan);
   public string GetDataAsync(string key, bool isEncrypted);
   public void DeleteDataAsync(string key);
}
