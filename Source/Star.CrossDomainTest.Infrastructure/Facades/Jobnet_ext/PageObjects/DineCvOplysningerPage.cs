using Microsoft.Playwright;
using SharpYaml.Tokens;
using Star.JobSearch.ClientApi.Shared;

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
        _deleteJobExperience = Arguments.Page.Locator("[data-testid^='btn-slet-arbejdserfaring-']");
        _updateJobExperience = Arguments.Page.Locator("[data-testid^='btn-rediger-arbejdserfaring-']");
        _filledOutjobExperience = Arguments.Page.GetByTestId("text-arbejdserfaring-udfyldt");
        _notFilledjobExperience = Arguments.Page.GetByTestId("text-arbejdserfaring-ikke-udfyldt");
        //tilføj-modal
        _createSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-tilfoejmodal");
        _createCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-tilfoejmodal");
        var createOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-tilfoej-arbejdserfaring-occupation");
        _createOccupationFieldJobExperience = createOccupationFieldJobExperience.GetByRole(AriaRole.Combobox);
        _createCheckboxJobExperience = Arguments.Page.GetByTestId("input-checkbox-tilfoejmodal");
        _createSaveAndAddNewJobExperience = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-tilfoejmodal");
        var createStartDatePickerParentDiv = Arguments.Page.GetByTestId("input-tilfoej-arbejdserfaring-dateGroup-startDate");
        _createStartDateJobExperience = createStartDatePickerParentDiv.GetByRole(AriaRole.Textbox);
        //rediger-modal
        _updateSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-redigermodal");
        _updateCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-redigermodal");
        _updateDeleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring-redigermodal");
        var updateOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-rediger-arbejdserfaring-occupation");
        _updateOccupationFieldJobExperience = updateOccupationFieldJobExperience.GetByRole(AriaRole.Combobox);
        var updateStartDatePickerParentDiv = Arguments.Page.GetByTestId("input-rediger-arbejdserfaring-dateGroup-startDate");
        _updateStartDateJobExperience = updateStartDatePickerParentDiv.GetByRole(AriaRole.Textbox);

        //Uddannelse-accordionen
        _educationAccordion = Arguments.Page.GetByTestId("btn-uddannelse-accordion");
        _createEducation = Arguments.Page.GetByTestId("btn-tilfoej-uddannelse");
        _deleteEducation = Arguments.Page.Locator("[data-testid^='btn-slet-uddannelse-']");
        _updateEducation = Arguments.Page.Locator("[data-testid^='btn-rediger-uddannelse-']");
        _filledOutEducation = Arguments.Page.GetByTestId("text-uddannelse-udfyldt");
        _notFilledOutEducation = Arguments.Page.GetByTestId("text-uddannelse-ikke-udfyldt");
        //tilføj-modal
        _createSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-tilfoejmodal");
        _createCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-tilfoejmodal");
        var createEducationField = Arguments.Page.GetByTestId("input-tilfoej-uddannelse-type");
        _createEducationField = createEducationField.GetByRole(AriaRole.Combobox);
        _createEducationLevel = Arguments.Page.Locator("[testid='input-tilfoej-uddannelse-level']");
        _createSaveAndAddNewEducation = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-uddannelse-tilfoejmodal");
        var createEndDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-tilfoej-uddannelse-dateGroup-enddate']");
        _createEndDateEducation = createEndDatePickerParentDiv.Locator("input[type='text']");
        //rediger-modal
        _updateSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-redigermodal");
        _updateCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-redigermodal");
        _updateDeleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse-redigermodal");
        var updateEducationField = Arguments.Page.Locator("div[data-testid='input-rediger-uddannelse-type']");
        _updateEducationField = updateEducationField.Locator("input[type='text']");
        _updateEducationLevel = Arguments.Page.GetByTestId("input-rediger-uddannelse-level");
        var updateEndDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-rediger-uddannelse-dateGroup-enddate']");
        _updateEndDateEducation = updateEndDatePickerParentDiv.Locator("input[type='text']");

        //kontaktinformation-accordionen
        _contactInfoAccordion = Arguments.Page.GetByTestId("btn-cv-kontaktinformation-accordion");
        _filledOutContactInfoCV = Arguments.Page.GetByTestId("text-kontaktinformation-udfyldt");
        _notFilledOutContactInfoCV = Arguments.Page.GetByTestId("text-kontaktinformation-ikke-udfyldt");

        //CV status
        _cvStatusOk = Arguments.Page.GetByTestId("text-cvstatus-klar-til-godkendelse");
        _cvStatusNotApproved = Arguments.Page.GetByTestId("text-cvstatus-ej-godkendt");
        _cvStatusNotApproved = Arguments.Page.GetByTestId("text-cvstatus-godkendt");
    }

    public Task OpretObligatoriskeDele(string stillingsbetegnelse = "Bager", string startDato = "02/2024",
        string uddannelse = "Pædagog", string slutdato = "2022")
    {
        return Execute(async arguments =>
        {
            await OpretArbejdserfaring(stillingsbetegnelse, startDato);
            await OpretUddannelse(uddannelse, slutdato);
        });
    }
    private Task OpretArbejdserfaring(string stillingsbetegnelse, string startDato)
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
    private Task OpretUddannelse(string uddannelse, string slutdato)
    {
        return Execute(async arguments =>
        {
            await _educationAccordion.ClickAsync();
            await _createEducation.ClickAsync();
            await _createEducationField.FillAsync(uddannelse);
            await _createEducationField.PressAsync("Enter");
            await ValidateCreateEducationLevelValues(_createEducationLevel);
            await _createEducationLevel.SelectOptionAsync(new[] { EducationLevelTypeCodeList.Folkeskole.ToString("D") });
            await _createEndDateEducation.FillAsync(slutdato);
            await _createEndDateEducation.PressAsync("Enter");
            await _createSaveEducation.ClickAsync();
        });
    }

    private static async Task ValidateCreateEducationLevelValues(ILocator createEducationLevel)
    {
        var levels = Enum.GetValues<EducationLevelTypeCodeList>();
        foreach (var value in levels)
        {
            await createEducationLevel.SelectOptionAsync(new[] { value.ToString("D") });
        }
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
            var firstElementUpdateJobExperience = _updateJobExperience.First;
            await firstElementUpdateJobExperience.ClickAsync();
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
            var firstElementUpdateEducation = _updateEducation.First;
            await firstElementUpdateEducation.ClickAsync();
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
        var firstDeleteButtonWorkExperience = _deleteEducation.First;
        return Execute(async arguments =>
        {
            await ClickAndWait(() => firstDeleteButtonWorkExperience.ClickAsync());
        });
    }

    private Task SletUddannelse()
    {
        var firstDeleteButtonEducation = _deleteEducation.First;
        return Execute(async arguments =>
        {
            await ClickAndWait(() => firstDeleteButtonEducation.ClickAsync());
        });
    }

    //private Task SletUddannelse()
    //{
    //    return Execute(async arguments =>
    //    {
    //        await ClickAndWait(() => _deleteEducation.ClickAsync());
    //    });
    //}

    public async Task TjekCvStatus()
    {
        var klarTilGodkendelse = Arguments.Page.GetByTestId("text-cvstatus-klar-til-godkendelse");
        var godkendt = Arguments.Page.GetByTestId("text-cvstatus-godkendt");

        // Check if either of the elements is visible
        bool klarTilGodkendelseIsVisible = await klarTilGodkendelse.IsVisibleAsync();
        bool godkendtIsVisible = await godkendt.IsVisibleAsync();

        // Assert that at least one element is visible
        if (klarTilGodkendelseIsVisible || godkendtIsVisible)
        {
            return;
        }
        else
        {
            throw new Exception("Kunne hverken finde CV status 'klar til godkendelse' eller 'godkendt'");
        }
    }

    public Task TjekArbejdserfaringStatus()
    {
        return Arguments.Page.EnsureThatTestIdExists("text-arbejdserfaring-udfyldt");
    }
    public Task TjekUddannelseStatus()
    {
        return Arguments.Page.EnsureThatTestIdExists("text-uddannelse-udfyldt");
    }
    public Task TjekKontaktinformationStatus()
    {
        return Arguments.Page.EnsureThatTestIdExists("text-kontaktinformation-udfyldt");
    }
}
