namespace Star.CrossDomainTest.Infrastructure.Helpers.Container.LogValidation.Ecs;

public class EcsEvent
{
    public DateTime Created { get; set; }
    public int Severity { get; set; }
    public string Timezone { get; set; }

    public string Action { get; set; }

    public string Id { get; set; }
}