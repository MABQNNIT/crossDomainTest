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
                              _filledOutjobExperience, _notFilledjobExperience, _createEducationLevel, _updateEducationLevel,
                              _CvStatusOk, _CvStatusNotApproved;


    public DineCvOplysningerPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _yourCvInformation = Arguments.Page.GetByTestId("link-dine-cv-oplysninger-sidemenu");

        //arbejdserfaring-accordionen
        _jobExperienceAccordion = Arguments.Page.GetByTestId("btn-arbejdserfaring-accordion");
        _createJobExperience = Arguments.Page.GetByTestId("btn-tilfoej-arbejdserfaring");
        _deleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring");
        _updateJobExperience = Arguments.Page.GetByTestId("btn-rediger-arbejdserfaring");
        _filledOutjobExperience = Arguments.Page.GetByTestId("text-arbejdserfaring-udfyldt");//tjek
        _notFilledjobExperience = Arguments.Page.GetByTestId("text-arbejdserfaring-ikke-udfyldt");//tjek
        //tilføj-modal
        _createSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-tilfoejmodal");
        _createCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-tilfoejmodal");
        //_createOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-tilfoejmodal");
        var createOccupationFieldJobExperience = Arguments.Page.Locator("div[data-testid='input-stillingsbetegnelse-tilfoejmodal']");
        _createOccupationFieldJobExperience = createOccupationFieldJobExperience.Locator("input[type='text']");

        _createCheckboxJobExperience = Arguments.Page.GetByTestId("input-checkbox-tilfoejmodal");
        _createSaveAndAddNewJobExperience = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-tilfoejmodal");
        var createStartDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-startdato-tilfoejmodal']");
        _createStartDateJobExperience = createStartDatePickerParentDiv.Locator("input[type='text']");
        //rediger-modal
        _updateSaveJobExperience = Arguments.Page.GetByTestId("btn-gem-arbejdserfaring-redigermodal");
        _updateCancelJobExperience = Arguments.Page.GetByTestId("btn-fortryd-arbejdserfaring-redigermodal");
        _updateDeleteJobExperience = Arguments.Page.GetByTestId("btn-slet-arbejdserfaring-redigermodal");
        //_updateOccupationFieldJobExperience = Arguments.Page.GetByTestId("input-stillingsbetegnelse-redigermodal");
        var updateOccupationFieldJobExperience = Arguments.Page.Locator("div[data-testid='input-stillingsbetegnelse-redigermodal']");
        _updateOccupationFieldJobExperience = updateOccupationFieldJobExperience.Locator("input[type='text']");
        var updateStartDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-startdato-redigermodal']");
        _updateStartDateJobExperience = updateStartDatePickerParentDiv.Locator("input[type='text']");

        //Uddannelse-accordionen
        _educationAccordion = Arguments.Page.GetByTestId("btn-uddannelse-accordion"); //tjek
        _createEducation = Arguments.Page.GetByTestId("btn-tilfoej-uddannelse"); //tjek
        _deleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse"); //tjek
        _updateEducation = Arguments.Page.GetByTestId("btn-rediger-uddannelse"); //tjek
        _filledOutEducation = Arguments.Page.GetByTestId("text-uddannelse-udfyldt"); //tjek
        _notFilledOutEducation = Arguments.Page.GetByTestId("text-uddannelse-ikke-udfyldt"); //tjek
        //tilføj-modal
        _createSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-tilfoejmodal"); //tjek
        _createCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-tilfoejmodal"); //tjek
        //_createEducationField = Arguments.Page.GetByTestId("input-uddannelse-tilfoejmodal"); //tjek todo
        var createEducationField = Arguments.Page.Locator("div[data-testid='input-uddannelse-tilfoejmodal']");
        _createEducationField = createEducationField.Locator("input[type='text']");
        //_createEducationLevel = Arguments.Page.GetByTestId("input-uddannelsesniveau-tilfoejmodal"); //tjek
        //var createEducationLevel = Arguments.Page.Locator("select[data-testid='input-uddannelsesniveau-tilfoejmodal']");
        //_createEducationLevel = createEducationLevel.Locator("input[type='select']");
        _createEducationLevel = Arguments.Page.Locator("[testid='input-uddannelsesniveau-tilfoejmodal']");
            _createEducationLevel.FocusAsync();
            _createEducationLevel.SelectOptionAsync(new[] { "1" });
        _createSaveAndAddNewEducation = Arguments.Page.GetByTestId("btn-gem-og-tilfoej-ny-uddannelse-tilfoejmodal"); //tjek
        var createEndDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-uddannelse-slutdato-tilfoejmodal']"); //tjek(skal måske tilrettes grunden genbrug af komponenter melle tilføj og rediger)
        _createEndDateEducation = createEndDatePickerParentDiv.Locator("input[type='text']");
        //rediger-modal
        _updateSaveEducation = Arguments.Page.GetByTestId("btn-gem-uddannelse-redigermodal"); //tjek
        _updateCancelEducation = Arguments.Page.GetByTestId("btn-fortryd-uddannelse-redigermodal"); //tjek
        _updateDeleteEducation = Arguments.Page.GetByTestId("btn-slet-uddannelse-redigermodal"); //tjek
        //_updateEducationField = Arguments.Page.GetByTestId("input-uddannelse-tilfoejmodal"); //todo skal rettes til når jobs-7053 er done
        var updateEducationField = Arguments.Page.Locator("div[data-testid='input-uddannelse-tilfoejmodal']");
        _updateEducationField = updateEducationField.Locator("input[type='text']");
        _updateEducationLevel = Arguments.Page.GetByTestId("input-uddannelseniveau-redigermodal");
        var updateEndDatePickerParentDiv = Arguments.Page.Locator("div[data-testid='input-uddannelse-slutdato-tilfoejmodal']");
        _updateEndDateEducation = updateEndDatePickerParentDiv.Locator("input[type='text']");

        //kontaktinformation-accordionen
        _contactInfoAccordion = Arguments.Page.GetByTestId("btn-cv-kontaktinformation-accordion"); //tjek
        _filledOutContactInfoCV = Arguments.Page.GetByTestId("text-kontaktinformation-udfyldt"); //tjek
        _notFilledOutContactInfoCV = Arguments.Page.GetByTestId("text-kontaktinformation-ikke-udfyldt");//tjek

        //CV status
        _CvStatusOk = Arguments.Page.GetByTestId("text-cvstatus-klar-til-godkendelse");//tjek
        _CvStatusNotApproved = Arguments.Page.GetByTestId("text-cvstatus-ej-godkendt");//tjek
    }

    public async Task GemObligatoriskeDele(string stillingsbetegnelse = "Bager", string startDato = "02/2024",
        string uddannelse = "Pædagog", string slutdato = "2022")
    {
        await GemArbejdserfaring(stillingsbetegnelse, startDato);
        await GemUddannelse(uddannelse, slutdato);
    }
    private async Task GemArbejdserfaring(string stillingsbetegnelse, string startDato)
    {
        await _jobExperienceAccordion.ClickAsync();
        await _createJobExperience.ClickAsync();
        await _createOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
        await _createOccupationFieldJobExperience.PressAsync("Enter");
        await _createStartDateJobExperience.FillAsync(startDato);
        await _createSaveJobExperience.ClickAsync();
    }
    private async Task GemUddannelse(string uddannelse, string slutdato)
    {
        await _educationAccordion.ClickAsync();
        await _createEducation.ClickAsync();
        await _createEducationField.FillAsync(uddannelse);
        await _createEducationField.PressAsync("Enter");
        await _createEducationLevel.ClickAsync();
        await _createEndDateEducation.FillAsync(slutdato);
        await _createEndDateEducation.PressAsync("Enter");
        await _createSaveEducation.ClickAsync();
    }

    public async Task RedigerObligatoriskeDele(string stillingsbetegnelse = "Kok", string startDato = "03/2023", 
        string uddannelse = "Jura", string slutdato = "2023")
    {
        await RedigerArbejdserfaring(stillingsbetegnelse, startDato);
        await RedigerUddannelse(uddannelse, slutdato);
    }
    private async Task RedigerArbejdserfaring(string stillingsbetegnelse, string startDato)
    {
        await _updateJobExperience.ClickAsync();
        await _updateOccupationFieldJobExperience.FillAsync(stillingsbetegnelse);
        await _updateOccupationFieldJobExperience.PressAsync("Enter");
        await _updateStartDateJobExperience.FillAsync(startDato);
        await _updateSaveJobExperience.ClickAsync();
    }
    private async Task RedigerUddannelse(string uddannelse, string slutdato)
    {
        await _updateEducation.ClickAsync();
        await _updateEducationField.FillAsync(uddannelse);
        await _updateEducationField.PressAsync("Enter");
        await _updateEndDateEducation.FillAsync(slutdato);
        await _updateEndDateEducation.PressAsync("Enter");
        await _updateSaveEducation.ClickAsync();
    }

    public async Task SletObligatoriskeDele()
    {
        await SletArbejdserfaring();
        await SletUddannelse();
    }
    private async Task SletArbejdserfaring()
    {
        await ClickAndWait(() => _deleteJobExperience.ClickAsync());
        //todo: hvordan valider vi på at det pågældende arbejdserfaring så også er slettet?
    }

    private async Task SletUddannelse()
    {
        await ClickAndWait(() => _deleteEducation.ClickAsync());
        //todo: hvordan valider vi på at det pågældende arbejdserfaring så også er slettet?
    }
    
    //hvordan implementer jeg det her i min kode?? todo
    private async Task<string> GetTextByTestId(string testId)
    {
        ILocator locator = _CvStatusOk.Page.GetByTestId(testId);
        string text = await locator.InnerTextAsync();
        return text.Trim();
    }
    public Task<string> TjekCvStatus()
    {
        return GetTextByTestId("text-cvstatus-klar-til-godkendelse");
    }
    public  Task<string> TjekArbejdserfaringStatus()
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

    /*     await ArbejdserfaringUdfyldt();
         await UddannelseUdfyldt();
         await KontaktinformationUdfyldt(); 
     }
     private async Task ArbejdserfaringUdfyldt()
     {
         await _jobExperienceAccordion.ClickAsync();
         await _filledOutjobExperience.IsVisibleAsync();
     }
     private async Task UddannelseUdfyldt()
     {
         await _educationAccordion.ClickAsync();
         await _filledOutEducation.IsVisibleAsync();
     }
     private async Task KontaktinformationUdfyldt()
     {
         await _contactInfoAccordion.ClickAsync();
         await _filledOutContactInfoCV.IsVisibleAsync();
     } */
}
