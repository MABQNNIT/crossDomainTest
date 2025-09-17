namespace Star.CrossDomainTest.Common.Helpers.Container.EnvironmentTypes
{
    public record JobnetEnvironment(CmsEnvironment? Cms) : IBff, IWebApp;
}