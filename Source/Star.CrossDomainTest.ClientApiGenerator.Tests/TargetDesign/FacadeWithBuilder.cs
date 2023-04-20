using System.Diagnostics;
using Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign.GenericBuilder;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.Foundation.Framework.Security;
using Star.JobSearch.ClientApi.V2.Cv;

namespace Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign;

public class FacadeWithBuilder : ServiceFacadeBase<CvClient>
{
    public FacadeWithBuilder(ITestPerson testPerson, ISecurityContext securityContext,
        IServiceProvider serviceProvider) : base(testPerson, securityContext, serviceProvider)
    {
    }

    public async Task CreatePreviousJobExperience(GenericBuilder<CreatePreviousJobExperienceInput>? builder = null)
    {
        builder ??= new GenericBuilder<CreatePreviousJobExperienceInput>().Default();

        var wrapper = builder.Build();
        var civilRegistrationIdentifier = wrapper.CivilRegistrationIdentifier;
        var activeOrganisation = wrapper.ActiveOrganisation;
        var requestUserMetadata = wrapper.RequestUserMetadata;
        var requestId = wrapper.RequestId;

        var requestDto = builder.CreateRequestDto();

        Debugger.Break();

        // Commented out due to lacking context.
        //await Execute(x => x.CreatePreviousJobExperienceAsync(civilRegistrationIdentifier, activeOrganisation,
        //    requestUserMetadata, requestId.ToString(), requestDto));
    }

    protected override string GetEndpoint()
    {
        throw new NotImplementedException();
    }

    protected override CvClient GetServiceClient(HttpClient httpClient)
    {
        throw new NotImplementedException();
    }
}