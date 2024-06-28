using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DineCvOplysningerPage : JobnetPageObjectWithMenuBase<DineCvOplysningerPage>
{
    private readonly ILocator _yourCvInformation, _jobExperienceAccordion, _addStartDateJobExperience, _addCheckboxJobExperience, _addSaveAndAddNewJobExperience, _addOccupationFieldJobExperience, _createJobExperience, _addCancelJobExperience, _deleteJobExperience, _addSaveJobExperience, _editSaveJobExperience, _educationAccordion, _updateJobExperience, _editCancelJobExperience, _editDeleteJobExperience;
    public DineCvOplysningerPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourCvInformation = Arguments.Page.GetByTestId("link-dine-cv-oplysninger");

        //arbejdserfaring-accordionen
        _jobExperienceAccordion = Arguments.Page.GetByTestId("btn-arbejdserfaring-accordion");
        _createJobExperience = Arguments.Page.GetByTestId("btn-tilfoej-arbejdserfaring");
        _deleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring");
        _updateJobExperience = Arguments.Page.GetByTestId("btn-rediger-arbejdserfaring");
        //tilføj-modal
        _addSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-tilfoejmodal");
        _addCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-tilfoejmodal");
        //_addOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-tilfoejmodal");
        _addCheckboxJobExperience = Arguments.Page.GetByTestId("input-checkbox-tilfoejmodal");
        _addSaveAndAddNewJobExperience = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-tilfoejmodal");
        _addStartDateJobExperience = Arguments.Page.GetByTestId("input-startdato-tilfoejmodal");
        //rediger-modal
        _editSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-redigermodal");
        _editCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-redigermodal");
        _editDeleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring-redigermodal");


        //Uddannelse-accordionen
        _educationAccordion = Arguments.Page.GetByTestId("btn-uddannelse-accordion");
    }
    public Task<DineCvOplysningerPage> OpenDineCvOplysninger()
    {
        return Execute(async arguments =>
        {
            await _yourCvInformation.ClickAsync();
            return new DineCvOplysningerPage(Arguments);
        });
    }
    public async Task GemObligatoriskeDele()
    {
        await GemArbejdserfaring();
        await UdfyldKontaktinformaiton();
        await GemUddannelse();
    }
    private async Task GemArbejdserfaring()
    {

        await _jobExperienceAccordion.ClickAsync();
        await _createJobExperience.ClickAsync();
        //await _addOccupationFieldJobExperience.ClickAsync();
        ////TODO: udfyld obligatoriske data
        //await _addSaveJobExperience.ClickAsync();
    }
    private Task UdfyldKontaktinformaiton()
    {
        return Task.CompletedTask;
    }
    private Task GemUddannelse()
    {
        return Task.CompletedTask;
    }
}
