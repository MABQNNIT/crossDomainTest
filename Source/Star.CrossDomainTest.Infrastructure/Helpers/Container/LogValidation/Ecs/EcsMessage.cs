namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;

public class EcsMessage
{
    public string? Endpoint { get; set; }
    public string? HttpMethod { get; set; }
    public int? ExecutionTime { get; set; }
}
