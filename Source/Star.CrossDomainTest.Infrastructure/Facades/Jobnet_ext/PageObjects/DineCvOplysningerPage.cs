using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DineCvOplysningerPage : JobnetPageObjectWithMenuBase<DineCvOplysningerPage>
{
    private readonly ILocator _yourCvInformation, _jobExperienceAccordion, _createStartDateJobExperience, _createCheckboxJobExperience,
                              _createSaveAndAddNewJobExperience, _createOccupationFieldJobExperience, _createJobExperience,
                              _createCancelJobExperience, _deleteJobExperience, _createSaveJobExperience, _updateSaveJobExperience,
                              _educationAccordion, _updateJobExperience, _updateCancelJobExperience, _updateDeleteJobExperience,
                              _updateOccupationFieldJobExperience, _updateStartDateJobExperience, _createEducation,
                              _deleteEducation, _updateEducation, _createSaveEducation, _createCancelEducation, _createEducationField,
                              _createSaveAndAddNewEducation, _createEndDateEducation, _updateSaveEducation, _updateCancelEducation,
                              _updateDeleteEducation, _updateEducationField, _updateEndDateEducation, _contactInfoAccordion,
                              _filledOutContactInfoCV, _notFilledOutContactInfoCV, _filledOutEducation, _notFilledOutEducation,
                              _filledOutjobExperience, _notFilledjobExperience, _createEducationLevel, _updateEducationLevel,
                              _cvStatusOk, _cvStatusNotApproved;


    public DineCvOplysningerPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourCvInformation = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");

        //arbejdserfaring-accordionen
        _jobExperienceAccordion = Arguments.Page.GetByTestId("btn-arbejdserfaring-accordion");
        _createJobExperience = Arguments.Page.GetByTestId("btn-tilfoej-arbejdserfaring");
        _deleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring");
        _updateJobExperience = Arguments.Page.GetByTestId("btn-rediger-arbejdserfaring");
        _filledOutjobExperience = Arguments.Page.GetByTestId("text-arbejdserfaring-udfyldt");
        _notFilledjobExperience = Arguments.Page.GetByTestId("text-arbejdserfaring-ikke-udfyldt");
        //tilføj-modal
        _createSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-tilfoejmodal");
        _createCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-tilfoejmodal");
        var createOccupationFieldJobExperience = Arguments.Page.Locator("div[data-testid='input-tilfoej-stillingsbetegnelse-occupation']");
        _createOccupationFieldJobExperience = createOccupationFieldJobExperience.Locator("input[type='text']");
        _createCheckboxJobExperience = Arguments.Page.GetByTestId("input-checkbox-tilfoejmodal");
        _createSaveAndAddNewJobExperience = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-tilfoejmodal");
        var createStartDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-tilfoej-stillingsbetegnelse-dateGroup-startDate']");
        _createStartDateJobExperience = createStartDatePickerParentDiv.Locator("input[type='text']");
        //rediger-modal
        _updateSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-redigermodal");
        _updateCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-redigermodal");
        _updateDeleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring-redigermodal");
        var updateOccupationFieldJobExperience = Arguments.Page.Locator("div[data-testid='input-rediger-stillingsbetegnelse-occupation']");
        _updateOccupationFieldJobExperience = updateOccupationFieldJobExperience.Locator("input[type='text']");
        var updateStartDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-rediger-stillingsbetegnelse-startDate']");
        _updateStartDateJobExperience = updateStartDatePickerParentDiv.Locator("input[type='text']");

        //Uddannelse-accordionen
        _educationAccordion = Arguments.Page.GetByTestId("btn-uddannelse-accordion");
        _createEducation = Arguments.Page.GetByTestId("btn-tilfoej-uddannelse");
        _deleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse");
        _updateEducation = Arguments.Page.GetByTestId("btn-rediger-uddannelse");
        _filledOutEducation = Arguments.Page.GetByTestId("text-uddannelse-udfyldt");
        _notFilledOutEducation = Arguments.Page.GetByTestId("text-uddannelse-ikke-udfyldt");
        //tilføj-modal
        _createSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-tilfoejmodal");
        _createCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-tilfoejmodal");
        var createEducationField = Arguments.Page.Locator("div[data-testid='input-tilfoej-uddannelse-type']");
        _createEducationField = createEducationField.Locator("input[type='text']");
        _createEducationLevel = Arguments.Page.Locator("[testid='input-tilfoej-uddannelse-level']");
        _createEducationLevel.FocusAsync();
        _createEducationLevel.SelectOptionAsync(new[] { "1" });
        _createSaveAndAddNewEducation = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-uddannelse-tilfoejmodal");
        var createEndDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-tilfoej-uddannelse-enddate']");
        _createEndDateEducation = createEndDatePickerParentDiv.Locator("input[type='text']");
        //rediger-modal
        _updateSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-redigermodal");
        _updateCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-redigermodal");
        _updateDeleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse-redigermodal");
        var updateEducationField = Arguments.Page.Locator("div[data-testid='input-rediger-uddannelse-type']");
        _updateEducationField = updateEducationField.Locator("input[type='text']");
        _updateEducationLevel = Arguments.Page.GetByTestId("input-rediger-uddannelse-level");
        var updateEndDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-rediger-uddannelse-enddate']");
        _updateEndDateEducation = updateEndDatePickerParentDiv.Locator("input[type='text']");

        //kontaktinformation-accordionen
        _contactInfoAccordion = Arguments.Page.GetByTestId("btn-cv-kontaktinformation-accordion");
        _filledOutContactInfoCV = Arguments.Page.GetByTestId("text-kontaktinformation-udfyldt");
        _notFilledOutContactInfoCV = Arguments.Page.GetByTestId("text-kontaktinformation-ikke-udfyldt");

        //CV status
        _cvStatusOk = Arguments.Page.GetByTestId("text-cvstatus-klar-til-godkendelse");
        _cvStatusNotApproved = Arguments.Page.GetByTestId("text-cvstatus-ej-godkendt");
    }

    public Task GemObligatoriskeDele(string stillingsbetegnelse = "Bager", string startDato = "02/2024",
        string uddannelse = "Pædagog", string slutdato = "2022")
    {
        return Execute(async arguments =>
        {
            await GemArbejdserfaring(stillingsbetegnelse, startDato);
            await GemUddannelse(uddannelse, slutdato);
        });
    }
    private Task GemArbejdserfaring(string stillingsbetegnelse, string startDato)
    {
        return Execute(async arguments =>
        {
            await _jobExperienceAccordion.ClickAsync();
            await _createJobExperience.ClickAsync();
            await _createOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
            await _createOccupationFieldJobExperience.PressAsync("Enter");
            await _createStartDateJobExperience.FillAsync(startDato);
            await _createSaveJobExperience.ClickAsync();
        });
    }
    private Task GemUddannelse(string uddannelse, string slutdato)
    {
        return Execute(async arguments =>
        {
            await _educationAccordion.ClickAsync();
            await _createEducation.ClickAsync();
            await _createEducationField.FillAsync(uddannelse);
            await _createEducationField.PressAsync("Enter");
            await _createEducationLevel.ClickAsync();
            await _createEndDateEducation.FillAsync(slutdato);
            await _createEndDateEducation.PressAsync("Enter");
            await _createSaveEducation.ClickAsync();
        });
    }

    public Task RedigerObligatoriskeDele(string stillingsbetegnelse = "Kok", string startDato = "03/2023",
        string uddannelse = "Jura", string slutdato = "2023")
    {
        return Execute(async arguments =>
        {
            await RedigerArbejdserfaring(stillingsbetegnelse, startDato);
            await RedigerUddannelse(uddannelse, slutdato);
        });
    }
    private Task RedigerArbejdserfaring(string stillingsbetegnelse, string startDato)
    {
        return Execute(async arguments =>
        {
            await _updateJobExperience.ClickAsync();
            await _updateOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
            await _updateOccupationFieldJobExperience.PressAsync("Enter");
            await _updateStartDateJobExperience.FillAsync(startDato);
            await _updateSaveJobExperience.ClickAsync();
        });
    }
    private Task RedigerUddannelse(string uddannelse, string slutdato)
    {
        return Execute(async arguments =>
        {
            await _updateEducation.ClickAsync();
            await _updateEducationField.FillAsync(uddannelse);
            await _updateEducationField.PressAsync("Enter");
            await _updateEndDateEducation.FillAsync(slutdato);
            await _updateEndDateEducation.PressAsync("Enter");
            await _updateSaveEducation.ClickAsync();
        });
    }

    public Task SletObligatoriskeDele()
    {
        return Execute(async arguments =>
        {
            await SletArbejdserfaring();
            await SletUddannelse();
        });
    }

    private Task SletArbejdserfaring()
    {
        return Execute(async arguments =>
        {
            await ClickAndWait(() => _deleteJobExperience.ClickAsync());
        });
    }

    private Task SletUddannelse()
    {
        return Execute(async arguments =>
        {
            await ClickAndWait(() => _deleteEducation.ClickAsync());
        });
    }

    private async Task<string> GetTextByTestId(string testId)
    {
        ILocator locator = _cvStatusOk.Page.GetByTestId(testId);
        string text = await locator.InnerTextAsync();
        return text.Trim();
    }
    public Task<string> TjekCvStatus()
    {
        return GetTextByTestId("text-cvstatus-klar-til-godkendelse");
        //return GetTextByTestId("text - cvstatus - ej - godkendt");
    }
    public Task<string> TjekArbejdserfaringStatus()
    {
        return GetTextByTestId("text-arbejdserfaring-udfyldt");
    }
    public Task<string> TjekUddannelseStatus()
    {
        return GetTextByTestId("text-uddannelse-udfyldt");
    }
    public Task<string> TjekKontaktinformationStatus()
    {
        return GetTextByTestId("text-kontaktinformation-udfyldt");
    }
}
