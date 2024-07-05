using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DineCvOplysningerPage : JobnetPageObjectWithMenuBase<DineCvOplysningerPage>
{
    private readonly ILocator _yourCvInformation, _jobExperienceAccordion, _addStartDateJobExperience, _addCheckboxJobExperience, 
                              _addSaveAndAddNewJobExperience, _addOccupationFieldJobExperience, _createJobExperience, 
                              _addCancelJobExperience, _deleteJobExperience, _addSaveJobExperience, _updateSaveJobExperience, 
                              _educationAccordion, _updateJobExperience, _updateCancelJobExperience, _updateDeleteJobExperience,
                              _updateOccupationFieldJobExperience, _updateStartDateJobExperience;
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
        _addOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-tilfoejmodal");
        _addCheckboxJobExperience = Arguments.Page.GetByTestId("input-checkbox-tilfoejmodal");
        _addSaveAndAddNewJobExperience = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-tilfoejmodal");
        _addStartDateJobExperience = Arguments.Page.GetByTestId("input-startdato-tilfoejmodal");
        //rediger-modal
        _updateSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-redigermodal");
        _updateCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-redigermodal");
        _updateDeleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring-redigermodal");
        _updateOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-redigermodal");
        _updateStartDateJobExperience = Arguments.Page.GetByTestId("input-startdato-redigermodal");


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
    public async Task GemObligatoriskeDele(string stillingsbetegnelse, string startDato)
    {
        await GemArbejdserfaring(stillingsbetegnelse, startDato);
        await UdfyldKontaktinformaiton();
        await GemUddannelse();
    }
  
    private async Task GemArbejdserfaring (string stillingsbetegnelse, string startDato)
    {
        await _jobExperienceAccordion.ClickAsync();
        await _createJobExperience.ClickAsync();
        await _addOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
        await _addStartDateJobExperience.FillAsync(startDato);
        await _addSaveJobExperience.ClickAsync();
    }
    public async Task RedigerObligatoriskeDele(string stillingsbetegnelse, string startDato)
    {
        await RedigerArbejdserfaring(stillingsbetegnelse, startDato);
    }
    private async Task RedigerArbejdserfaring(string stillingsbetegnelse, string startDato)
    {
        await _jobExperienceAccordion.ClickAsync();
        await _updateJobExperience.ClickAsync();
        await _updateOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
        await _updateStartDateJobExperience.FillAsync(startDato);
        await _updateSaveJobExperience.ClickAsync();
    }
    public async Task SletObligatoriskeDele()
    {
        await SletArbejdserfaring();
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

    private Task UdfyldKontaktinformaiton()
    {
        return Task.CompletedTask;
    }
    private Task GemUddannelse()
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
