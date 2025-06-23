using Star.JobSearch.ClientApi.V1.Joboenske;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch;

public partial class JoboenskeV1Facade
{
    public Task CreateJoboensker(string conceptUriDa, Guid? aliasIdentifier = null, bool harUddannelse = true, int? maanederMedErfaring = 12, int? aarSidstBrugt = 2022)
    {
        JoboenskerDto request = new JoboenskerDto(new[] { new JoboenskeDto(aarSidstBrugt, aliasIdentifier, conceptUriDa, harUddannelse, maanederMedErfaring) });
        return CreateJoboensker(request);
    }
}