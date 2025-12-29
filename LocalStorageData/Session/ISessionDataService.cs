namespace RS.Utilities.LocalStorageData.Session;

public interface ISessionDataService
{
    public void SaveDataAsync(string key, string data);
    public string GetDataAsync(string key);
    public void DeleteDataAsync(string key);
}
