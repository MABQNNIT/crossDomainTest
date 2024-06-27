using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DineCvOplysningerPage : JobnetPageObjectWithMenuBase<DineCvOplysningerPage>
{
    private readonly ILocator _yourCvInformation, _jobExperienceAccordion, _createJobExperience, _cancelJobExperience, _deleteJobExperience, _addSaveJobExperience, _editSaveJobExperience, _educationAccordion, _updateJobExperience;
    public DineCvOplysningerPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourCvInformation = Arguments.Page.GetByTestId("link-dine-cv-oplysninger");

        _jobExperienceAccordion = Arguments.Page.GetByTestId("btn-arbejdserfaring-accordion");

        _createJobExperience = Arguments.Page.GetByTestId("btn-tilfoej-arbejdserfaring");
        _deleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring");
        _addSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-tilfoejmodal");
        _cancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-tilfoejmodal");
        //_occupation

        _editSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-redigermodal");
        _updateJobExperience = Arguments.Page.GetByTestId("btn-rediger-arbejdserfaring");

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
        await _addSaveJobExperience.ClickAsync();
        await _updateJobExperience.ClickAsync();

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
