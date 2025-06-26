//using Star.AuthAccessEngine.CrossDomainTest;

//namespace Star.CrossDomainTest.Tests;

//public static class TestIdentityCreatorExtensions
//{
//    public static ITestIdentityCreator CreateSystem2SystemIdentity(this ITestIdentityCreator testIdentityCreator, string subjectserialnumber = null)
//    {
//        testIdentityCreator
//            .WithSystem2SystemUser(true)
//            //.WithIdentityTypeId(IdentityTypeCodeList.System2System)
//            .WithIdentityKey(subjectserialnumber ?? Guid.NewGuid().ToString("D"))
//            .WithDisplayName("System to System Test Identity")
//            .AsActiveIdentity()
//            .WithLastLogon(DateTime.Today.AddMinutes(-30));

//        return testIdentityCreator;
//    }
//}