using System.Globalization;
using System.Threading;

namespace Com2Com.Services;

public static class LocaleManager
{
    public static void Initialize()
    {
        var culture = CultureInfo.CurrentUICulture;
        if (culture.TwoLetterISOLanguageName == "zh")
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("zh-CN");
        }
        else
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en");
        }
    }
}
