using Star.JobSearch.ClientApi.V2.Cv;
using Star.JobSearch.ClientApi.Shared;

namespace Star.CrossDomainTest.ClientApiGenerator.Tests.TargetDesign.GenericBuilder;

internal static class CreatePreviousJobExperienceWrapperExtensions
{
    public static GenericBuilder<CreatePreviousJobExperienceInput> Default(
        this GenericBuilder<CreatePreviousJobExperienceInput> @this)
    {
        @this.With(wrapper => wrapper.AliasIdentifier = Guid.NewGuid());
        @this.With(wrapper => wrapper.ConceptUriDa = "ConceptUriDa");
        @this.With(wrapper => wrapper.Description = "Description");
        @this.With(wrapper => wrapper.Start = DateTime.MinValue);
        @this.With(wrapper => wrapper.End = DateTime.MaxValue);
        @this.With(wrapper => wrapper.SkillsGained = "SkillsGained");
        @this.With(wrapper => wrapper.Title = "Title");
        @this.With(wrapper => wrapper.Employer = "Employer");

        @this.With(wrapper => wrapper.RequestUserMetadata = JobSearchHeaderFactoryDummy.CreateRequestUserMetadata());
        @this.With(wrapper => wrapper.CivilRegistrationIdentifier = "0123456789");
        @this.With(wrapper => wrapper.ActiveOrganisation = JobSearchHeaderFactoryDummy.CreateActiveOrganisation());
        return @this;
    }

    public static GenericBuilder<CreatePreviousJobExperienceInput> HansemannLuchter(
        this GenericBuilder<CreatePreviousJobExperienceInput> @this)
    {
        @this.With(wrapper => wrapper.CivilRegistrationIdentifier = "1111119999");
        return @this;
    }

    public static GenericBuilder<CreatePreviousJobExperienceInput> ForLangtCpr(
        this GenericBuilder<CreatePreviousJobExperienceInput> @this)
    {
        @this.With(wrapper => wrapper.CivilRegistrationIdentifier = "012345678999");
        return @this;
    }
    public static GenericBuilder<CreatePreviousJobExperienceInput> ForKortCpr(
        this GenericBuilder<CreatePreviousJobExperienceInput> @this)
    {
        @this.With(wrapper => wrapper.CivilRegistrationIdentifier = "01234567");
        return @this;
    }
    
    public static CreatePreviousJobExperienceRequestDto CreateRequestDto(
        this GenericBuilder<CreatePreviousJobExperienceInput> @this)
    {
        var wrapper = @this.Build();
        return new CreatePreviousJobExperienceRequestDto(
            wrapper.AliasIdentifier,
            wrapper.ConceptUriDa,
            wrapper.Description,
            wrapper.Employer,
            wrapper.End,
            wrapper.SkillsGained,
            wrapper.Start,
            wrapper.Title);
    }
}