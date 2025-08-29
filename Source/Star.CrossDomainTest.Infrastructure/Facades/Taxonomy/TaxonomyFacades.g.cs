using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.Foundation.Framework.Security;
using System;
using System.CodeDom.Compiler;
using Star.CrossDomainTest.Common.Helpers.TestUtils;

namespace Star.CrossDomainTest.Infrastructure.Facades.Taxonomy
{
    [GeneratedCode("Star.CrossDomainTest.CodeGenerator", null)]
    public partial class TaxonomyFacades : IFacades
    {
        public TaxonomyFacades(TestPerson testPerson, ISecurityContext securityContext, IServiceProvider serviceProvider)
        {
            CodeLists = new CodeListsFacades(testPerson, securityContext, serviceProvider);
            EscoStar = new EscoStarFacades(testPerson, securityContext, serviceProvider);
            Qualifications = new QualificationsFacades(testPerson, securityContext, serviceProvider);
            SpecialHierarchyService = new SpecialHierarchyServiceFacades(testPerson, securityContext, serviceProvider);
        }

        public CodeListsFacades CodeLists { get; }
        public EscoStarFacades EscoStar { get; }
        public QualificationsFacades Qualifications { get; }
        public SpecialHierarchyServiceFacades SpecialHierarchyService { get; }
    }
}
