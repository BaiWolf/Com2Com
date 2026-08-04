// Auto-generated resource accessor
#nullable enable
using System.Globalization;
using System.Resources;

namespace Com2Com;

public static class Strings
{
    private static ResourceManager? _resourceManager;

    public static ResourceManager ResourceManager
    {
        get
        {
            if (_resourceManager == null)
            {
                _resourceManager = new ResourceManager("Com2Com.Resources.Strings", typeof(Strings).Assembly);
            }
            return _resourceManager;
        }
    }

    public static string AppTitle => ResourceManager.GetString("AppTitle", CultureInfo.CurrentUICulture) ?? "";
    public static string Port1 => ResourceManager.GetString("Port1", CultureInfo.CurrentUICulture) ?? "";
    public static string Port2 => ResourceManager.GetString("Port2", CultureInfo.CurrentUICulture) ?? "";
    public static string Port => ResourceManager.GetString("Port", CultureInfo.CurrentUICulture) ?? "";
    public static string BaudRate => ResourceManager.GetString("BaudRate", CultureInfo.CurrentUICulture) ?? "";
    public static string DataBits => ResourceManager.GetString("DataBits", CultureInfo.CurrentUICulture) ?? "";
    public static string Parity => ResourceManager.GetString("Parity", CultureInfo.CurrentUICulture) ?? "";
    public static string StopBits => ResourceManager.GetString("StopBits", CultureInfo.CurrentUICulture) ?? "";
    public static string OpenPort => ResourceManager.GetString("OpenPort", CultureInfo.CurrentUICulture) ?? "";
    public static string ClosePort => ResourceManager.GetString("ClosePort", CultureInfo.CurrentUICulture) ?? "";
    public static string RefreshPorts => ResourceManager.GetString("RefreshPorts", CultureInfo.CurrentUICulture) ?? "";
    public static string LogTitle => ResourceManager.GetString("LogTitle", CultureInfo.CurrentUICulture) ?? "";
    public static string SaveLog => ResourceManager.GetString("SaveLog", CultureInfo.CurrentUICulture) ?? "";
    public static string ClearLog => ResourceManager.GetString("ClearLog", CultureInfo.CurrentUICulture) ?? "";
    public static string TimeHeader => ResourceManager.GetString("TimeHeader", CultureInfo.CurrentUICulture) ?? "";
    public static string DirectionHeader => ResourceManager.GetString("DirectionHeader", CultureInfo.CurrentUICulture) ?? "";
    public static string HexDataHeader => ResourceManager.GetString("HexDataHeader", CultureInfo.CurrentUICulture) ?? "";
    public static string Bytes => ResourceManager.GetString("Bytes", CultureInfo.CurrentUICulture) ?? "";
    public static string SaveLogFilter => ResourceManager.GetString("SaveLogFilter", CultureInfo.CurrentUICulture) ?? "";
    public static string SaveLogError => ResourceManager.GetString("SaveLogError", CultureInfo.CurrentUICulture) ?? "";
    public static string OpenPortError => ResourceManager.GetString("OpenPortError", CultureInfo.CurrentUICulture) ?? "";
    public static string ErrorTitle => ResourceManager.GetString("ErrorTitle", CultureInfo.CurrentUICulture) ?? "";
    public static string LogHeaderLine => ResourceManager.GetString("LogHeaderLine", CultureInfo.CurrentUICulture) ?? "";
    public static string Serial1Rx => ResourceManager.GetString("Serial1Rx", CultureInfo.CurrentUICulture) ?? "";
    public static string Serial1Tx => ResourceManager.GetString("Serial1Tx", CultureInfo.CurrentUICulture) ?? "";
    public static string Serial2Rx => ResourceManager.GetString("Serial2Rx", CultureInfo.CurrentUICulture) ?? "";
    public static string Serial2Tx => ResourceManager.GetString("Serial2Tx", CultureInfo.CurrentUICulture) ?? "";
    public static string Port3 => ResourceManager.GetString("Port3", CultureInfo.CurrentUICulture) ?? "";
    public static string Serial3Rx => ResourceManager.GetString("Serial3Rx", CultureInfo.CurrentUICulture) ?? "";
    public static string Serial3Tx => ResourceManager.GetString("Serial3Tx", CultureInfo.CurrentUICulture) ?? "";
}