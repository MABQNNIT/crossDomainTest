namespace Star.CrossDomainTest.Common.Helpers.CustomHttpClient;

internal interface ICustomHandler
{
    public Guid? CorrelationId { get; }
}
