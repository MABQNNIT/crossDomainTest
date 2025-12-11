using Star.CrossDomainTest.Common.Impersonation;
using System.Runtime.InteropServices;

namespace Star.CrossDomainTest.Infrastructure.Impersonation;

internal static class WindowsCredentialReader
{
    private const int CRED_TYPE_GENERIC = 1;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct CredentialStruct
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

        bool success = NativeMethods.CredRead(target, CRED_TYPE_GENERIC, 0, out credPtr);

        if (!success)
        {
            throw new InvalidOperationException($"""
                Credentials not found in Credential Manager. 
                Add an entry in 'Generic Credentials'. 
                Set 'Internet or network address' to {target}. 
                Set 'Username' and 'Password' to your StarCloud credentials.
                """);
        }

        try
        {
            var cred = Marshal.PtrToStructure<CredentialStruct>(credPtr);

            string username = Marshal.PtrToStringUni(cred.UserName) ?? throw new InvalidOperationException("Username is null");
            string? password = null;

            if (cred.CredentialBlob != IntPtr.Zero)
            {
                password = Marshal.PtrToStringUni(cred.CredentialBlob, (int)cred.CredentialBlobSize / 2);
            }

            return new Credential(username, password ?? throw new InvalidOperationException("Password is null"));
        }
        finally
        {
            NativeMethods.CredFree(credPtr);
        }
    }
}
