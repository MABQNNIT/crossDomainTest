using Star.CrossDomainTest.Common.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class EksterneDataFacades : IFacades
    {
        public EksterneDataFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            AsylData = new AsylDataFacades(testPerson, securityContext, serviceProvider);
            Borgerstamdata = new BorgerstamdataFacades(testPerson, securityContext, serviceProvider);
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            CountryInformation = new CountryInformationFacades(testPerson, securityContext, serviceProvider);
            DynamicText = new DynamicTextFacades(testPerson, securityContext, serviceProvider);
            EIndkomst = new EIndkomstFacades(testPerson, securityContext, serviceProvider);
            Jobcenter = new JobcenterFacades(testPerson, securityContext, serviceProvider);
            Myndighedsrelation = new MyndighedsrelationFacades(testPerson, securityContext, serviceProvider);
            PersonStatus = new PersonStatusFacades(testPerson, securityContext, serviceProvider);
            SUOplysninger = new SUOplysningerFacades(testPerson, securityContext, serviceProvider);
            Uddannelsesinstitution = new UddannelsesinstitutionFacades(testPerson, securityContext, serviceProvider);
            UnemploymentFund = new UnemploymentFundFacades(testPerson, securityContext, serviceProvider);
        }

        public AsylDataFacades AsylData { get; }
        public BorgerstamdataFacades Borgerstamdata { get; }
        public CodeListsFacades CodeLists { get; }
        public CountryInformationFacades CountryInformation { get; }
        public DynamicTextFacades DynamicText { get; }
        public EIndkomstFacades EIndkomst { get; }
        public JobcenterFacades Jobcenter { get; }
        public MyndighedsrelationFacades Myndighedsrelation { get; }
        public PersonStatusFacades PersonStatus { get; }
        public SUOplysningerFacades SUOplysninger { get; }
        public UddannelsesinstitutionFacades Uddannelsesinstitution { get; }
        public UnemploymentFundFacades UnemploymentFund { get; }
    }
}
