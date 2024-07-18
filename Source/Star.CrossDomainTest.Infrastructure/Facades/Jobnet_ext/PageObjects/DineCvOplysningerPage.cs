using Microsoft.AspNetCore.Components.Forms;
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
                              _filledOutjobExperience, _notFilledjobExperience;

    //todo: hvor skal denne metode placeres i filstrukturen?
    private static async Task ClickAndWait(Func<Task> fn, int numberOfClicks, int delayInMs = 500)
    {
        for (var i = 0; i < numberOfClicks; i++)
        {
            await fn();
            await Task.Delay(delayInMs);
        }
    }

    public DineCvOplysningerPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourCvInformation = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");
        
        //arbejdserfaring-accordionen
        _jobExperienceAccordion = Arguments.Page.GetByTestId("btn-arbejdserfaring-accordion");
        _createJobExperience = Arguments.Page.GetByTestId("btn-tilfoej-arbejdserfaring");
        _deleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring");
        _updateJobExperience = Arguments.Page.GetByTestId("btn-rediger-arbejdserfaring");
        //todo: sæt id'er på i jobnetkode
        _filledOutjobExperience = Arguments.Page.GetByTestId("text-arbejdserfaring-udfyldt");
        _notFilledjobExperience = Arguments.Page.GetByTestId("text-arbejdserfaring-ikke-udfyldt");
        //tilføj-modal
        _createSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-tilfoejmodal");
        _createCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-tilfoejmodal");
        _createOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-tilfoejmodal");
        _createCheckboxJobExperience = Arguments.Page.GetByTestId("input-checkbox-tilfoejmodal");
        _createSaveAndAddNewJobExperience = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-tilfoejmodal");
        var createStartDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-startdato-tilfoejmodal']");
        _createStartDateJobExperience = createStartDatePickerParentDiv.Locator("input[type='text']");
        //rediger-modal
        _updateSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-redigermodal");
        _updateCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-redigermodal");
        _updateDeleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring-redigermodal");
        _updateOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-redigermodal");
        var updateStartDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-startdato-redigermodal']");
        _updateStartDateJobExperience = updateStartDatePickerParentDiv.Locator("input[type='text']");

        //Uddannelse-accordionen
        _educationAccordion = Arguments.Page.GetByTestId("btn-uddannelse-accordion");
        _createEducation = Arguments.Page.GetByTestId("btn-tilfoej-uddannelse");
        _deleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse");
        _updateEducation = Arguments.Page.GetByTestId("btn-rediger-uddannelse");
        //todo: sæt id'er på i jobnetkode
        _filledOutEducation = Arguments.Page.GetByTestId("text-uddannelse-udfyldt");
        _notFilledOutEducation = Arguments.Page.GetByTestId("text-uddannelse-ikke-udfyldt");
        //tilføj-modal
        _createSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-tilfoejmodal");
        _createCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-tilfoejmodal");
        _createEducationField = Arguments.Page.GetByTestId("input-uddannelse-tilfoejmodal");
        _createSaveAndAddNewEducation = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-uddannelse-tilfoejmodal");
        var createEndDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-uddannelse-slutdato-tilfoejmodal']");
        _createEndDateEducation = createEndDatePickerParentDiv.Locator("input[type='text']");
        //rediger-modal
        _updateSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-redigermodal");
        _updateCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-redigermodal");
        _updateDeleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse-redigermodal");
        _updateEducationField = Arguments.Page.GetByTestId("input-uddannelse-redigermodal");
        var updateEndDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-uddannelse-slutdato-redigermodal']");
        _updateEndDateEducation = updateEndDatePickerParentDiv.Locator("input[type='text']");

        //kontaktinformation-accordionen
        //todo: sæt id'er på i jobnetkode
        _contactInfoAccordion = Arguments.Page.GetByTestId("btn-CV-kontaktinformation-accordion");
        _filledOutContactInfoCV = Arguments.Page.GetByTestId("text-kontaktinformation-udfyldt");
        _notFilledOutContactInfoCV = Arguments.Page.GetByTestId("text-kontaktinformation-ikke-udfyldt");
    }

    public async Task GemObligatoriskeDele(string stillingsbetegnelse, string startDato) //string uddannelse, string slutdato)
    {
        await GemArbejdserfaring(stillingsbetegnelse, startDato);
        await Task.Delay(5000);
        //await GemUddannelse(uddannelse, slutdato);
        await Task.Delay(5000);
        //await GemKontaktinformaiton();
    }
        private async Task GemArbejdserfaring (string stillingsbetegnelse, string startDato)
        {
            await _jobExperienceAccordion.ClickAsync();
            await _createJobExperience.ClickAsync();       
            await _createOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
            await _createStartDateJobExperience.FillAsync(startDato);
            await _createSaveJobExperience.ClickAsync();
        }
        private async Task GemUddannelse (string uddannelse, string slutdato)
        {
            await _educationAccordion.ClickAsync();
            await _createEducation.ClickAsync();
            await _createEducationField.FillAsync(uddannelse);
            await _createEndDateEducation.FillAsync(slutdato);
            await _createSaveEducation.ClickAsync();
        }
        private async Task GemKontaktinformation()
        {
        await _contactInfoAccordion.ClickAsync();
        }

    public async Task RedigerObligatoriskeDele(string stillingsbetegnelse, string startDato, string uddannelse, string slutdato)
    {
        await RedigerArbejdserfaring(stillingsbetegnelse, startDato);
        await RedigerUddannelse(uddannelse, slutdato);
        
    }
        private async Task RedigerArbejdserfaring(string stillingsbetegnelse, string startDato)
        {
            await _jobExperienceAccordion.ClickAsync();
            await _updateJobExperience.ClickAsync();
            await _updateOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
            await _updateStartDateJobExperience.FillAsync(startDato);
            await _updateSaveJobExperience.ClickAsync();
        }
        private async Task RedigerUddannelse(string uddannelse, string slutdato)
        {
            await _educationAccordion.ClickAsync();
            await _updateEducation.ClickAsync();
            await _updateEducationField.FillAsync(uddannelse);
            await _updateEndDateEducation.FillAsync(slutdato);
            await _updateSaveEducation.ClickAsync();
        }

    public async Task SletObligatoriskeDele()
    {
        await SletArbejdserfaring();
        await SletUddannelse();
    }
        private async Task SletArbejdserfaring()
        {
            await _jobExperienceAccordion.ClickAsync();
            await ClickAndWait(
                () => _deleteJobExperience.ClickAsync(),
                2
                );
            //todo: hvordan valider vi på at det pågældende arbejdserfaring så også er slettet?
        }

        private async Task SletUddannelse()
        {
            await _educationAccordion.ClickAsync();
            await ClickAndWait(
                () => _deleteEducation.ClickAsync(),
                2
                );
            //todo: hvordan valider vi på at det pågældende arbejdserfaring så også er slettet?
        }

    private Task UdfyldKontaktinformaiton()
    {
        return Task.CompletedTask;
    }

    
}
