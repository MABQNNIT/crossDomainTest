using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;

namespace Star.CrossDomainTest.Common.Impersonation;

internal static partial class NativeMethods
{
    [LibraryImport("advapi32.dll", SetLastError = true, EntryPoint = "LogonUserW", StringMarshalling = StringMarshalling.Utf16)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool LogonUser(string username, string domain, string password, int logonType, int logonProvider, out SafeAccessTokenHandle token);

    [LibraryImport("advapi32.dll", EntryPoint = "CredReadW", SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    [return: MarshalAs(UnmanagedType.Bool)]
    public static partial bool CredRead(string target, int type, int flags, out IntPtr credentialPtr);

    [LibraryImport("advapi32.dll", SetLastError = true)]
    public static partial void CredFree(IntPtr buffer);
}
