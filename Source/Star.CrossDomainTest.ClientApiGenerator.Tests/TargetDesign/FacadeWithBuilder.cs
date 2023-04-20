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

    public async Task CreatePreviousJobExperience(params Func<GenericBuilder<CreatePreviousJobExperienceInput>, GenericBuilder<CreatePreviousJobExperienceInput>>[] builderConfigs)
    {
        var builder = new GenericBuilder<CreatePreviousJobExperienceInput>().Default();
        builderConfigs.ToList().ForEach(c => c.Invoke(builder));
        await CreatePreviousJobExperience(builder);
    }

    public async Task CreatePreviousJobExperience(GenericBuilder<CreatePreviousJobExperienceInput>? builder = null)
    {
        // Hvis builder ikke er specificeret, brug default. Default() metoden er en extension metode.
        builder ??= new GenericBuilder<CreatePreviousJobExperienceInput>().Default();

        var wrapper = builder.Build();
        var civilRegistrationIdentifier = wrapper.CivilRegistrationIdentifier;
        var activeOrganisation = wrapper.ActiveOrganisation;
        var requestUserMetadata = wrapper.RequestUserMetadata;
        var requestId = wrapper.RequestId;

        // CreateRequestDto er ligeledes en extensionmetode, der bruges til at generere den konkrete Dto type (CreatePreviousJobExperienceRequestDto),
        // som bruges i ClientAPIet, ud fra det, der er specificeret i builder. Dtoen kan ikke bruges direkte i builderen, da den ikke tillader delvis 
        // konstruktion via object initializers.
        // Det kan være vi lige skal finde en bedre måde at gøre dette!
        var requestDto = builder.CreateRequestDto();

        Debugger.Break();

        // Udkommenteret, fordi jeg ikke gad sætte alle afhængigheder op.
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