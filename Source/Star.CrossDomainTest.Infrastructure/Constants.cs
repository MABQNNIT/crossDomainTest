using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure
{
    public class Constants
    {
        public const string
            ModerniseringFunktionscertifikatFid = "CVR:14814833-FID:9200000001043",
            CertificatePassword = "xuuqxk9791GUWC"; //password in source code is by exception accepted as the pw is only used for this cert.

        public static string GetProfileDataConnectionString(bool isLocalhost, DockerComponentWithPort component)
        {
            string server = isLocalhost ? ".,1434" : "profiledata-db.star.localhost,1433";
            return $@"Server={server};Database=ProfileData; User Id=sa; Password=Tes!!t1_23;Trusted_Connection=False;Pooling=true;trustservercertificate=true";
        }

        public static string GetStagingDwhConnectionString(bool isLocalhost, DockerComponentWithPort component)
        {
            string server = isLocalhost ? ".,1436" : "staging_dwh-db.star.localhost,1433";
            return $@"Server={server};Database=Staging_DWH; User Id=sa; Password=Tes!!t1_23;Trusted_Connection=False;Pooling=true;trustservercertificate=true";
        }

        public static string GetJobSearchUserConnectionString(bool isLocalhost, DockerComponentWithPort component)
        {
            string server = isLocalhost ? ".,1435" : "jobsearch-db.star.localhost,1433";
            return $@"Server={server};Database=JobSearch; User Id=sa; Password=Tes!!t1_23;Trusted_Connection=False;Pooling=true;trustservercertificate=true";
        }

        public static string GetEksternKommunikationUserConnectionString(bool isLocalhost, DockerComponentWithPort component)
        {
            string server = isLocalhost ? ".,1437" : "eksternkommunikation-db.star.localhost,1433";
            return $@"Server={server};Database=EksternKommunikation; User Id=sa; Password=Tes!!t1_23;Trusted_Connection=False;Pooling=true;trustservercertificate=true";
        }
    }
}
