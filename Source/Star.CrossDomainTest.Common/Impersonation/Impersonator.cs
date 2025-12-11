using Microsoft.Extensions.Configuration;
using Microsoft.Win32.SafeHandles;
using Star.CrossDomainTest.Common.Impersonation;
using Star.Foundation.Framework.Configuration;
using System.Runtime.InteropServices;
using System.Security.Principal;

namespace Star.CrossDomainTest.Infrastructure.Impersonation;

internal static class Impersonator
{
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
        using SafeAccessTokenHandle tokenHandle = Logon(target, credentials);
#pragma warning disable CA1416 // Validate platform compatibility
        return WindowsIdentity.RunImpersonated(tokenHandle, function);
#pragma warning restore CA1416 // Validate platform compatibility
    }

    private static bool ShouldUseImpersonation()
    {
        return ConfigurationHelper.GetStarConfigurationRoot().GetValue<bool?>("ImpersonateStarCloudUser") == true;
    }

    private static SafeAccessTokenHandle Logon(string target, Credential credentials)
    {
        bool success = NativeMethods.LogonUser(
            credentials.Username,
            target,
            credentials.Password,
            9,   // LOGON32_LOGON_NEW_CREDENTIALS
            0,   // LOGON32_PROVIDER_DEFAULT
            out SafeAccessTokenHandle tokenHandle);

        if (!success)
        {
            var error = Marshal.GetLastWin32Error();
            throw new InvalidOperationException("LogonUser failed: " + error);
        }

        return tokenHandle;
    }
}
