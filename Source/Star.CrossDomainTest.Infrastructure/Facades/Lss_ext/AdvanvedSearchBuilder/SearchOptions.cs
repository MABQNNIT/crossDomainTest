namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.AdvanvedSearchBuilder;

public record SearchOptions
{
    internal SearchOptions()
    {

    }
    public string? JobCenterIndex { get; init; }
    public string? UnemploymentFundIndex { get; init; }
    public string? PersonCategoryIndex { get; init; }
    public string? ClientCategoryIndex { get; init; }
    public string? HasNoContactGroup { get; init; }
    public string? ContactGroupIndex { get; init; }
    public string? EnrollmentValue { get; init; }
    public string? InsuredValue { get; init; }
    //public string? HasJobnetAccount { get; init; }
    public string? HasIntegrationContract { get; init; }
    public string? HasUnemploymentCounters { get; init; }
    public string? HasNoAbsence { get; init; }
    public string? Absence { get; init; }
    public string? BirthdateFrom { get; init; }
    public string? BirthdateTo { get; init; }
    public string Rows { get; init; } = "100";
}