using Star.Borgerindsats.CrossDomainTest;
using Star.Borgerkommunikation.CrossDomainTest;
using Star.CrossDomainTest.Common.Helpers.Interfaces;
using Star.EksterneData.CrossDomainTest;
using Star.EksternKommunikation.CrossDomainTest;
using Star.Foundation.CrossDomainTestFramework;
using Star.Foundation.Framework.Security;
using Star.JobSearch.CrossDomainTest;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Match.CrossDomainTest;
using Star.VirksomhedsIndsats.CrossDomainTest;
using Star.VisiteringOgStatus.CrossDomainTest;
using Star.Ydelsesudstilling.CrossDomainTest;

namespace Star.CrossDomainTest.Common.Helpers
{
    internal class CreateApplicationMapper
    {
        public static readonly IDictionary<StarApplication, Type> ApplicationTypeMap = new Dictionary<StarApplication, Type>
        {
            { StarApplication.Borgerindsats, typeof(IBorgerindsatsTestPersonCreator) },
            { StarApplication.Borgerkommunikation, typeof(IBorgerkommunikationTestPersonCreator) },
            { StarApplication.EksterneData, typeof(IEksterneDataTestPersonCreator) },
            { StarApplication.EksternKommunikation, typeof(IEksternKommunikationTestPersonCreator) },
            { StarApplication.JobSearch, typeof(IJobSearchTestPersonCreator) },
            { StarApplication.Kontaktforloeb, typeof(IKontaktforloebTestPersonCreator) },
            { StarApplication.Match, typeof(IMatchTestPersonCreator) },
            { StarApplication.Medlemskabstilknytning, typeof(IMedlemskabstilknytningTestPersonCreator) },
            { StarApplication.VisiteringOgStatus, typeof(IVisiteringOgStatusTestPersonCreator) },
            { StarApplication.Virksomhedsindsats, typeof(IVirksomhedsIndsatsTestPersonCreator) },
            { StarApplication.Ydelsesudstilling, typeof(IYdelsesudstillingTestPersonCreator) },
        };

        public static Type GetCreatorTypeForApplication(StarApplication application)
        {
            if (ApplicationTypeMap.TryGetValue(application, out var type))
            {
                return type;
            }

            throw new NotSupportedException($"The application '{application}' is not supported.");
        }

        public static bool IsApplicationSupported(StarApplication application)
        {
            return ApplicationTypeMap.ContainsKey(application);
        }

        public static StarApplication GetApplicationForCreatorType<T>() where T : ITestPersonCreator
        {
            return GetApplicationForCreatorType(typeof(T));
        }

        public static StarApplication GetApplicationForCreatorType(Type creatorType)
        {
            foreach (var kvp in ApplicationTypeMap)
            {
                if (kvp.Value == creatorType)
                {
                    return kvp.Key;
                }
            }

            throw new NotSupportedException($"The creator type '{creatorType.FullName}' is not supported.");
        }
    }
}
