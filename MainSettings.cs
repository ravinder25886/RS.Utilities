// Ignore Spelling: Dev

namespace RS.Utilities;

public class MainSettings
{
    public string? AppName { get; set; }
    public string? WebSiteURL { get; set; }
    public string? EmailFooterMessage { get; set; }
    public string? EmailFooterHeader { get; set; }
    public string? SupportEmail { get; set; }
    public string? DevTeamEmails { get; set; }
    public string? OrganizationDBConnection { get; set; }
    public bool IsErrorLogEmailNotificationOn { get; set; } = false;
    public string Local_EncryptionDecryption_Key { get; set; } = "";
    public string ErrorLogDatabase { get; set; }= "ErrorLogDB";
    public int HideJobSector { get; set; }
    public int BasicSkillId { get; set; }
}
public class OTPSetting
{
    public int OTPLength { get; set; }
    public int Login_ExpiryTime { get; set; }
    public int LodgeIn_UserDataExpiryTime { get; set; }
    public int SinUp_ExpiryTime { get; set; }
}
