namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.EnvironmentTypes
{
    public record JobnetEnvironment(CmsEnvironment? Cms) : IBff, IWebApp;
}