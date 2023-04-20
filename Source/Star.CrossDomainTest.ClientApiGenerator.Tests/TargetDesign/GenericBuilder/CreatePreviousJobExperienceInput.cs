using Star.JobSearch.ClientApi.Shared;

namespace Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign.GenericBuilder;

public class CreatePreviousJobExperienceInput
{
    public string Title { get; set; }

    public string ConceptUriDa { get; set; }

    public Guid? AliasIdentifier { get; set; }

    public string Employer { get; set; }

    public string Description { get; set; }

    public string SkillsGained { get; set; }

    public DateTime Start { get; set; }

    public DateTime? End { get; set; }

    public string CivilRegistrationIdentifier { get; set; }

    public ActiveOrganisationDto ActiveOrganisation { get; set; }
    
    public RequestUserMetadataDto RequestUserMetadata { get; set; }
    
    public Guid RequestId { get; set; }
}