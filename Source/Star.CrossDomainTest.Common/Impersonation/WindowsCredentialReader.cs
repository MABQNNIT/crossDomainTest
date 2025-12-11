using System.Runtime.InteropServices;

namespace Star.CrossDomainTest.Infrastructure.Impersonation;

internal static class WindowsCredentialReader
{
    public const int CRED_TYPE_GENERIC = 1;

    [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    public static extern bool CredRead(
        string target,
        int type,
        int flags,
        out IntPtr credentialPtr);

    [DllImport("advapi32.dll", SetLastError = true)]
    public static extern void CredFree(IntPtr buffer);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    public struct CREDENTIAL
    {
        public uint Flags;
        public uint Type;

        public IntPtr TargetName;
        public IntPtr Comment;

        public System.Runtime.InteropServices.ComTypes.FILETIME LastWritten;
        public uint CredentialBlobSize;

        public IntPtr CredentialBlob; // password (UTF-16)

        public uint Persist;
        public uint AttributeCount;

        public IntPtr Attributes;
        public IntPtr TargetAlias;
        public IntPtr UserName;
    }

    public static Credential GetCredential(string target)
    {
        IntPtr credPtr;

        bool success = CredRead(
            target,
            CRED_TYPE_GENERIC,
            0,
            out credPtr);

        if (!success)
        {
            int error = Marshal.GetLastWin32Error();

            throw new InvalidOperationException($"""
                Credentials not found in Credential Manager. 
                Add an entry in 'Generic Credentials'. 
                Set 'Internet or network address' to {target}. 
                Set 'Username' and 'Password' to your StarCloud credentials.
                """);
        }

        try
        {
            var cred = Marshal.PtrToStructure<CREDENTIAL>(credPtr);

            string username = Marshal.PtrToStringUni(cred.UserName);
            string password = null;

            if (cred.CredentialBlob != IntPtr.Zero)
            {
                password = Marshal.PtrToStringUni(cred.CredentialBlob, (int)cred.CredentialBlobSize / 2);
            }

            return new Credential(username, password);
        }
        finally
        {
            CredFree(credPtr);
        }
    }
}
