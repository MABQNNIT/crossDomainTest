using Star.Foundation.Framework.Metadata;
using Star.Foundation.Framework.Security;

namespace Star.CrossDomainTest.Common.DataAccess
{
    internal static class Extensions
    {
        public static ISecurityContext ToSecurityContext(this IMetadata metadata)
        {
            return new SecurityContextBuilder()
                .WithImpersonatedAuthority(metadata.RegisteredByAuthority)
                .WithCallingAuthority(metadata.RegisteredByCallerAuthority)
                .WithCaller(metadata.RegisteredByCaller.UserFullName, metadata.RegisteredByCaller.UserIdentifier, metadata.RegisteredByCaller.UserEmail, metadata.RegisteredByCaller.UserTypeIdentifier, [])
                .Build();
        }
    }
}
