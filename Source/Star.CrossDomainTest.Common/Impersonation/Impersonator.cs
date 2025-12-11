using Microsoft.Extensions.Configuration;
using Microsoft.Win32.SafeHandles;
using Star.Foundation.Framework.Configuration;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace Star.CrossDomainTest.Infrastructure.Impersonation;

internal static class Impersonator
{
    [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
    public static extern bool LogonUser(string username, string domain, string password, int logonType, int logonProvider, out IntPtr token);

    public static T Impersonate<T>(Func<T> function)
    {
        if (!OperatingSystem.IsWindows())
        {
            return function();
        }

        bool impersonateStarCloudUser = ShouldUseImpersonation();

        if (!impersonateStarCloudUser)
        {
            return function();
        }

        const string target = "test.ad.starcloud.dk";
        var credentials = WindowsCredentialReader.GetCredential(target);
        using SafeAccessTokenHandle tokenHandle = LogOn(target, credentials);

        return WindowsIdentity.RunImpersonated(tokenHandle, function);
    }

    private static bool ShouldUseImpersonation()
    {
        return ConfigurationHelper.GetStarConfigurationRoot().GetValue<bool>("ImpersonateStarCloudUser") == true;
    }

    private static SafeAccessTokenHandle LogOn(string target, Credential credentials)
    {
        IntPtr tokenPtr;

        bool success = LogonUser(
            credentials.Username,
            target,
            credentials.Password,
            9,   // LOGON32_LOGON_NEW_CREDENTIALS
            0,   // LOGON32_PROVIDER_DEFAULT
            out tokenPtr);

        if (!success)
        {
            var error = Marshal.GetLastWin32Error();
            throw new Exception("LogonUser failed: " + error);
        }
        var tokenHandle = new SafeAccessTokenHandle(tokenPtr);
        return tokenHandle;
    }
}
