using Star.JobSearch.ClientApi.V1.Joboenske;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobSearch
{
    public partial class JoboenskeV1Facade
    {
        public async Task CreateJoboensker(string conceptUriDa, Guid? aliasIdentifier = null, bool harUddannelse = true, int? maanederMedErfaring = 12, int? aarSidstBrugt = 2022)
        {
            JoboenskerDto request = new JoboenskerDto(new[] { new JoboenskeDto(aliasIdentifier, conceptUriDa, harUddannelse, maanederMedErfaring, aarSidstBrugt) });
            await CreateJoboensker(request);
        }
    }
}