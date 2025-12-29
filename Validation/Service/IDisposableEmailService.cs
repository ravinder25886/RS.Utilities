namespace RS.Utilities.Validation.Service;

public interface IDisposableEmailService
{
   public bool IsDisposable(string email);
   public void ReloadDomains();
}
