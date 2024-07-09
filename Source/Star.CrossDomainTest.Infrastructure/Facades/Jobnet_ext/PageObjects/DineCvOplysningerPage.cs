using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DineCvOplysningerPage : JobnetPageObjectWithMenuBase<DineCvOplysningerPage>
{
    private readonly ILocator _yourCvInformation, _jobExperienceAccordion, _addStartDateJobExperience, _addCheckboxJobExperience, 
                              _addSaveAndAddNewJobExperience, _addOccupationFieldJobExperience, _createJobExperience, 
                              _addCancelJobExperience, _deleteJobExperience, _addSaveJobExperience, _updateSaveJobExperience, 
                              _educationAccordion, _updateJobExperience, _updateCancelJobExperience, _updateDeleteJobExperience,
                              _updateOccupationFieldJobExperience, _updateStartDateJobExperience, _createEducation,
                              _deleteEducation, _updateEducation, _addSaveEducation, _addCancelEducation, _addEducationField,
                              _addSaveAndAddNewEducation, _addEndDateEducation, _updateSaveEducation, _updateCancelEducation,
                              _updateDeleteEducation, _updateEducationField, _updateEndDateEducation;
    public DineCvOplysningerPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourCvInformation = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");

        //arbejdserfaring-accordionen
        _jobExperienceAccordion = Arguments.Page.GetByTestId("btn-arbejdserfaring-accordion");
        _createJobExperience = Arguments.Page.GetByTestId("btn-tilfoej-arbejdserfaring");
        _deleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring");
        _updateJobExperience = Arguments.Page.GetByTestId("btn-rediger-arbejdserfaring");
        //tilføj-modal
        _addSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-tilfoejmodal");
        _addCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-tilfoejmodal");
        _addOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-tilfoejmodal");
        _addCheckboxJobExperience = Arguments.Page.GetByTestId("input-checkbox-tilfoejmodal");
        _addSaveAndAddNewJobExperience = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-tilfoejmodal");
        var addDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-startdato-tilfoejmodal']");
        _addStartDateJobExperience = addDatePickerParentDiv.Locator("input[type='text']");
        //rediger-modal
        _updateSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-redigermodal");
        _updateCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-redigermodal");
        _updateDeleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring-redigermodal");
        _updateOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-redigermodal");
        var updateDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-startdato-redigermodal']");
        _updateStartDateJobExperience = updateDatePickerParentDiv.Locator("input[type='text']");

        //Uddannelse-accordionen
        _educationAccordion = Arguments.Page.GetByTestId("btn-uddannelse-accordion");
        _createEducation = Arguments.Page.GetByTestId("btn-tilfoej-uddannelse");
        _deleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse");
        _updateEducation = Arguments.Page.GetByTestId("btn-rediger-uddannelse");
        //tilføj-modal
        _addSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-tilfoejmodal");
        _addCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-tilfoejmodal");
        _addEducationField = Arguments.Page.GetByTestId("input-uddannelse-tilfoejmodal");
        _addSaveAndAddNewEducation = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-uddannelse-tilfoejmodal");
        _addEndDateEducation = Arguments.Page.GetByTestId("input-slutdato-uddannelse-tilfoejmodal");
        //rediger-modal
        _updateSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-redigermodal");
        _updateCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-redigermodal");
        _updateDeleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse-redigermodal");
        _updateEducationField = Arguments.Page.GetByTestId("input-uddannelse-redigermodal");
        _updateEndDateEducation = Arguments.Page.GetByTestId("input-uddannelse-slutdato-redigermodal");
    }

    public async Task GemObligatoriskeDele(string stillingsbetegnelse, string startDato)
    {
        await GemArbejdserfaring(stillingsbetegnelse, startDato);
        //await Task.Delay(5000);
        //await GemUddannelse();
        //await UdfyldKontaktinformaiton();
    }
        private async Task GemArbejdserfaring (string stillingsbetegnelse, string startDato)
        {
            await _jobExperienceAccordion.ClickAsync();
            await _createJobExperience.ClickAsync();       
            //await _addOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
            await _addStartDateJobExperience.FillAsync(startDato);
            await _addSaveJobExperience.ClickAsync();
        }
        private async Task GemUddannelse(string uddannelse, string slutdato)
        {
            await _educationAccordion.ClickAsync();
            await _createEducation.ClickAsync();
            await _addEducationField.FillAsync(uddannelse);
            await _addEndDateEducation.FillAsync(slutdato);
            await _addSaveEducation.ClickAsync();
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

    //todo: hvor skal denne metode placeres i filstrukturen?
    private static async Task ClickAndWait(Func<Task> fn, int numberOfClicks, int delayInMs = 500)
    {
        for(var i = 0; i < numberOfClicks; i++)
        {
            await fn();
            await Task.Delay(delayInMs);
        }
    }
}
