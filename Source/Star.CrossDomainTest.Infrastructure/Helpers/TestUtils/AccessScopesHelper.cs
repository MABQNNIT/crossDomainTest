//using Star.AuthAccessEngine.CodeLists;
//using Star.AuthAccessEngine.CrossDomainTest;
//using Star.Foundation.Framework.CodeListEnums;

//namespace Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;

//public static class AccessScopesHelper
//{
//    public static ITestIdentityCreator WithJobcenterGentofteAccess(this ITestIdentityCreator source) =>
//        source
//            .WithAccessAsJobcenter(AuthAccessHelper.GetOrganisationCodeForJobcenterGentofte());

//    public static ITestIdentityCreator WithStarAccess(this ITestIdentityCreator source) =>
//        source
//        .WithAccessScope(AccessScopeCodeList.TaxonomyStarOnlyWrite, OrganisationTypeCodeList.STAR, Convert.ToString((int)StarApplication.Taxonomy))
//        .WithAccessScope(AccessScopeCodeList.YdelsesudstillingStarOnlyRead, OrganisationTypeCodeList.STAR, Convert.ToString((int)StarApplication.Ydelsesudstilling))
//        .WithAccessScope(AccessScopeCodeList.EksternKommunikationBeskedtypeStarOnlyRead, OrganisationTypeCodeList.STAR, Convert.ToString((int)StarApplication.EksterneData))
//        .WithAccessScope(AccessScopeCodeList.KompositMinplanRead, OrganisationTypeCodeList.STAR, Convert.ToString((int)StarApplication.Komposit))
//        .WithAccessAsSTAR(StarApplication.DFDG, AccessRoleCodeList.STAR)
//        .WithAccessAsSTAR(StarApplication.Komposit, AccessRoleCodeList.STAR)
//        .WithAccessAsSTAR(StarApplication.JobSearch, AccessRoleCodeList.STAR);
//}