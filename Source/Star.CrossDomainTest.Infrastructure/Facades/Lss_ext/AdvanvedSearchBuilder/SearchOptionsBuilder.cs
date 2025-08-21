namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.AdvanvedSearchBuilder;

public class SearchOptionsBuilder : IContactGroupSelector
{
    private SearchOptions _options = new();

    private SearchOptionsBuilder()
    {
    }
    public static IContactGroupSelector Create()
    {
        return new SearchOptionsBuilder();
    }

    SearchOptionsBuilder IContactGroupSelector.IngenKontaktgruppe()
    {

        return this;
    }

    SearchOptionsBuilder IContactGroupSelector.AsDagpengeModtager()
    {
        _options = _options with { ContactGroupIndex = "1" };
        return this;
    }

    SearchOptionsBuilder IContactGroupSelector.AsKontanthjaelpsmodtager()
    {
        _options = _options with { ContactGroupIndex = "2" };
        return this;
    }

    public SearchOptionsBuilder WithJobCenterIndex(string jobCenterIndex)
    {
        _options = _options with { JobCenterIndex = jobCenterIndex };
        return this;
    }

    public SearchOptionsBuilder WithUnemploymentFundIndex(string unemploymentFundIndex)
    {
        _options = _options with { UnemploymentFundIndex = unemploymentFundIndex };
        return this;
    }

    public SearchOptionsBuilder WithPersonCategoryIndex(string personCategoryIndex)
    {
        _options = _options with { PersonCategoryIndex = personCategoryIndex };
        return this;
    }

    public SearchOptionsBuilder WithClientCategoryIndex(string clientCategoryIndex)
    {
        _options = _options with { ClientCategoryIndex = clientCategoryIndex };
        return this;
    }

    public SearchOptionsBuilder WithHasNoContactGroupIndex(string hasNoContactGroup)
    {
        _options = _options with { HasNoContactGroup = hasNoContactGroup };
        return this;
    }

    public SearchOptionsBuilder WithContactGroupIndex(string contactGroupIndex)
    {
        _options = _options with { ContactGroupIndex = contactGroupIndex };
        return this;
    }

    public SearchOptionsBuilder WithEnrollmentValue(string enrollmentValue)
    {
        _options = _options with { EnrollmentValue = enrollmentValue };
        return this;
    }

    public SearchOptionsBuilder WithInsuredValue(string insuredValue)
    {
        _options = _options with { InsuredValue = insuredValue };
        return this;
    }

    /*public SearchOptionsBuilder WithHasJobnetAccount(string hasJobnetAccount)
    {
        _options = _options with { HasJobnetAccount = hasJobnetAccount };
        return this;
    }
    
    public SearchOptionsBuilder WithHasIntegrationContract(string hasIntegrationContract)
    {
        _options = _options with { HasIntegrationContract = hasIntegrationContract };
        return this;
    }*/

    public SearchOptionsBuilder WithHasUnemploymentCounters(string hasUnemploymentCounters)
    {
        _options = _options with { HasUnemploymentCounters = hasUnemploymentCounters };
        return this;
    }

    public SearchOptionsBuilder WithHasNoAbsence(string hasNoAbsence)
    {
        _options = _options with { HasNoAbsence = hasNoAbsence };
        return this;
    }

    public SearchOptionsBuilder WithAbsence(string absence)
    {
        _options = _options with { Absence = absence };
        return this;
    }

    public SearchOptionsBuilder WithBirthdateFrom(string birthdateFrom)
    {
        _options = _options with { BirthdateFrom = birthdateFrom };
        return this;
    }

    public SearchOptionsBuilder WithBirthdateTo(string birthdateTo)
    {
        _options = _options with { BirthdateTo = birthdateTo };
        return this;
    }

    public SearchOptionsBuilder WithRows(int rows)
    {
        _options = _options with { Rows = rows.ToString() };
        return this;
    }

    public SearchOptions Build()
    {
        return _options;
    }
}