namespace DispatchLedger.Models;

public class AppSettings
{
    public string ApplicationName { get; set; } = "";
    public string Version { get; set; } = "";
    public bool EnableRegistration { get; set; }
    public int MaxLogInAttempts { get; set; }
}