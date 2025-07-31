using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class JoblogPage : JobnetPageObjectWithMenuBase<JoblogPage>
{
    private readonly ILocator _createJoblog, _createLogOtherEntry, _createJoblogOccupation, _createJoblogSubmissionDeadline, _createJoblogWorktimeFulltime,
                                _createJoblogWorktimeParttime, _createJoblogParttimeHoursPerWeek, _createJoblogCompanyname, _createJoblogCompanyPostalCode,
                                _createJoblogCompanyCity, _createJoblogSearchStatusNotApplied, _createJoblogSearchStatusApplied, _createJoblogSearchStatusInterview,
                                _createJoblogSearchStatusCompleted, _createJoblogApplicationTypePostedPosition, _createJoblogApplicationTypeUnsolicited,
                                _createJoblogApplicationTypeNetwork, _createJoblogAppliedDigital, _createJoblogAppliedPersonal, _createJoblogAppliedByPhone,
                                _createJoblogCancel, _createJoblogSave, _createlogOtherEntryDescription, _createlogOtherEntryName, _createlogOtherEntryPostalCode,
                                _createlogOtherEntryCity, _createLogOtherEntryCancel, _createLogOtherEntrySave, _createJoblogSubmissionDate, _updateLogOtherEntryDelete, _updateJoblogCancel,
                                _updateJoblogSave, _updateJoblogDelete, _updateJoblogOccupation, _updateJoblogSubmissionDeadline, _updateJoblogWorktimeFulltime,
                                _updateJoblogWorktimeParttime, _updateJoblogParttimeHoursPerWeek, _updateJoblogCompanyname, _updateJoblogCompanyPostalCode,
                                _updateJoblogCompanyCity, _updateJoblogSearchStatusNotApplied, _updateJoblogSearchStatusApplied, _updateJoblogSearchStatusInterview,
                                _updateJoblogSearchStatusCompleted, _updateJoblogApplicationTypePostedPosition, _updateJoblogApplicationTypeUnsolicited,
                                _updateJoblogApplicationTypeNetwork, _updateJoblogAppliedDigital, _updateJoblogAppliedPersonal, _updateJoblogAppliedByPhone,
                                _updatelogOtherEntryDescription, _updatelogOtherEntryName, _updatelogOtherEntryPostalCode, _updatelogOtherEntryCity, _joblogCardEditButtons,
                                _joblogCardMarkAsClosed, _joblogCardStatusNotApplied, _joblogCardStatusApplied, _joblogCardStatusInterview, _createJoblogUploadJobAdFilePdf,
                                _createJoblogUploadCvFilePdf, _createJoblogUploadJobApplicationFilePdf, _createLogOtherEntryStatusCompleted, _waitForBffResponse, _waitForSelectorRoleOption;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, _waitCallResponseOccupationSearch200BFF, _waitCallResponseGetPostalDistricy200BFF;

    public JoblogPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
         
        //general joblog

        _createJoblog = Arguments.Page.GetByTestId("btn-opret-joblog");
        _createLogOtherEntry = Arguments.Page.GetByTestId("btn-opret-anden-aktvitet");

        //tilføj joblog
        _createJoblogCancel = Arguments.Page.GetByTestId("btn-opret-joblog-fortryd");
        _createJoblogSave = Arguments.Page.GetByTestId("btn-opret-joblog-gem");

        //Om jobbet
        var createJoblogOccupation = Arguments.Page.GetByTestId("input-opret-joblog-occupation");
        _createJoblogOccupation = createJoblogOccupation.GetByRole(AriaRole.Combobox);
        var createJoblogSubmissionDeadline = Arguments.Page.GetByTestId("input-opret-joblog-submissionDeadline");
        _createJoblogSubmissionDeadline = createJoblogSubmissionDeadline.GetByRole(AriaRole.Textbox);
        var createJoblogSubmissionDate = Arguments.Page.GetByTestId("input-opret-joblog-submissionDate");
        _createJoblogSubmissionDate = createJoblogSubmissionDate.GetByRole(AriaRole.Textbox);
       
        _createJoblogWorktimeFulltime = Arguments.Page.GetByTestId("input-opret-joblog-jobType-Fuldtid");
        _createJoblogWorktimeParttime = Arguments.Page.GetByTestId("input-opret-joblog-jobType-Deltid");
        _createJoblogParttimeHoursPerWeek = Arguments.Page.GetByTestId("input-opret-joblog-hoursPerWeek");
        
        //Om arbejdspladsen
        _createJoblogCompanyname = Arguments.Page.GetByTestId("input-opret-joblog-name");
        //var createJoblogCompanyPostalCode = Arguments.Page.Locator("[data-testid='testId-AsyncAutocomplete'] input[role='combobox']");
        _createJoblogCompanyPostalCode = Arguments.Page.GetByTestId("postal-district-typeahead"); //createJoblogCompanyPostalCode.GetByRole(AriaRole.Combobox);
        _createJoblogCompanyCity = Arguments.Page.Locator("[id='postal-district-typeahead'");

        //Om din jobsøgning
        //Hvor langt er du med at søge dette job?
        _createJoblogSearchStatusNotApplied = Arguments.Page.GetByTestId("input-opret-joblog-searchStatus-IkkeSoegt");
        _createJoblogSearchStatusApplied = Arguments.Page.GetByTestId("input-opret-joblog-searchStatus-Soegt");
        _createJoblogSearchStatusInterview = Arguments.Page.GetByTestId("input-opret-joblog-searchStatus-Samtale");
        _createJoblogSearchStatusCompleted = Arguments.Page.GetByTestId("input-joblog-status-afsluttet");
        //Hvordan fandt du jobbet?
        _createJoblogApplicationTypePostedPosition = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeFound-OpslaaetStilling");
        _createJoblogApplicationTypeUnsolicited = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeFound-Uopfordret");
        _createJoblogApplicationTypeNetwork = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeFound-GennemNetvaerk");
        //Hvordan søgte du jobbet?
        _createJoblogAppliedDigital = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeApplied-Digitalt");
        _createJoblogAppliedPersonal = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeApplied-Personligt");
        _createJoblogAppliedByPhone = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeApplied-Telefon");
        //tilføj pdf-fil (cv,ansøgning,jobannonce)
        _createJoblogUploadJobAdFilePdf = Arguments.Page.GetByTestId("btn-tilfoej-jobannonce");
        _createJoblogUploadCvFilePdf = Arguments.Page.GetByTestId("btn-tilfoej-cv");
        _createJoblogUploadJobApplicationFilePdf = Arguments.Page.GetByTestId("btn-tilfoej-jobansoegning");

        //rediger joblog
        _updateJoblogCancel = Arguments.Page.GetByTestId("btn-rediger-joblog-fortryd");
        _updateJoblogSave = Arguments.Page.GetByTestId("btn-rediger-joblog-gem");
        _updateJoblogDelete = Arguments.Page.GetByTestId("btn-rediger-joblog-slet");
        
        //Om jobbet
        var updateJoblogOccupation = Arguments.Page.GetByTestId("input-rediger-joblog-occupation");
        _updateJoblogOccupation = updateJoblogOccupation.GetByRole(AriaRole.Combobox);
        var updateJoblogSubmissionDeadline = Arguments.Page.GetByTestId("input-rediger-joblog-submissionDeadline");
        _updateJoblogSubmissionDeadline = updateJoblogSubmissionDeadline.GetByRole(AriaRole.Textbox);
        _updateJoblogWorktimeFulltime = Arguments.Page.GetByTestId("input-rediger-joblog-jobType-Fuldtid");
        _updateJoblogWorktimeParttime = Arguments.Page.GetByTestId("input-rediger-joblog-jobType-Deltid");
        _updateJoblogParttimeHoursPerWeek = Arguments.Page.GetByTestId("input-rediger-joblog-hoursPerWeek");
        
        //Om arbejdspladsen
        _updateJoblogCompanyname = Arguments.Page.GetByTestId("input-rediger-joblog-name");
        //var updateJoblogCompanyPostalCode = Arguments.Page.GetByTestId("input-opret-joblog-virksomhed-postnummer");
        _updateJoblogCompanyPostalCode = Arguments.Page.Locator("[data-testid='testId-AsyncAutocomplete'] input[role='combobox']");//updateJoblogCompanyPostalCode.GetByRole(AriaRole.Combobox);
        _updateJoblogCompanyCity = Arguments.Page.GetByTestId("input-opret-joblog-virksomhed-by");
        
        //Om din jobsøgning
        //Hvor langt er du med at søge dette job?
        _updateJoblogSearchStatusNotApplied = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-IkkeSoegt");
        _updateJoblogSearchStatusApplied = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-Soegt");
        _updateJoblogSearchStatusInterview = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-Samtale");
        //_updateJoblogSearchStatusCompleted = Arguments.Page.GetByTestId("input-joblog-status-afsluttet"); - Vil blive fjernet i fremtidig US
        //Hvordan fandt du jobbet?
        _updateJoblogApplicationTypePostedPosition = Arguments.Page.GetByTestId("input-rediger-joblog-applicationFormTypeFound-OpslaaetStilling");
        _updateJoblogApplicationTypeUnsolicited = Arguments.Page.GetByTestId("input-rediger-joblog-applicationFormTypeFound-Uopfordret");
        _updateJoblogApplicationTypeNetwork = Arguments.Page.GetByTestId("input-rediger-joblog-applicationFormTypeFound-GennemNetvaerk");
        //Hvordan søgte du jobbet?
        _updateJoblogAppliedDigital = Arguments.Page.GetByTestId("input-rediger-joblog-applicationFormTypeApplied-Digitalt");
        _updateJoblogAppliedPersonal = Arguments.Page.GetByTestId("input-rediger-joblog-applicationFormTypeApplied-Personligt");
        _updateJoblogAppliedByPhone = Arguments.Page.GetByTestId("input-rediger-joblog-applicationFormTypeApplied-Telefon");


        //Anden aktivitet
        _createLogOtherEntryCancel = Arguments.Page.GetByTestId("btn-anden-aktivitet-fortryd");
        _createLogOtherEntrySave = Arguments.Page.GetByTestId("btn-anden-aktivitet-gem");
        _updateLogOtherEntryDelete = Arguments.Page.GetByTestId("btn-anden-aktivitet-slet");
        //tilføj anden aktivitet
        //Hvilken slags aktivitet er det?
        _createlogOtherEntryDescription = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-description");
        //Om aktiviteten
        _createlogOtherEntryName = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-name");
        var createlogOtherEntryPostalCode = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-postnummer");
        _createlogOtherEntryPostalCode = createlogOtherEntryPostalCode.GetByRole(AriaRole.Combobox);
        _createlogOtherEntryCity = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-by");
        _createLogOtherEntryStatusCompleted = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-status-afsluttet");

        //rediger anden aktivitet  
        //Hvilken slags aktivitet er det?
        _updatelogOtherEntryDescription = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-description");
        //Om aktiviteten
        _updatelogOtherEntryName = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-name");

        //joblog card
        _joblogCardEditButtons = Arguments.Page.Locator("[data-testid^='btn-joblogcard-rediger-']");
        _joblogCardMarkAsClosed = Arguments.Page.Locator("[data-testid^='input-joblogcard-afsluttet-']");
        _joblogCardStatusNotApplied = Arguments.Page.Locator("[data-testid^='input-joblogcard-status-ikke-soegt-']");
        _joblogCardStatusApplied = Arguments.Page.Locator("[data-testid^='input-joblogcard-status-soegt-']");
        _joblogCardStatusInterview = Arguments.Page.Locator("[data-testid^='input-joblogcard-status-samtale-']");

        //waits
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseOccupationSearch200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/OccupationSearch?") && response.Status == 200);
        _waitCallResponseGetPostalDistricy200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/EksterneData/GetPostalDistricts?") && response.Status == 200);


    }

    public Task OpretJoblogObligatoriskeFelterOgFiler(string stilling = "Bager", string dato = "25-10-2024", string virksomhedsnavn = "Novo", string postnummer = "8000",
                            string ansøgningsdato = "04-04-2024")
    {
        return Execute(async arguments =>
        {
            await _createJoblog.ClickAsync();
            await _createJoblogOccupation.FillAsync(stilling);
            await _waitCallResponseOccupationSearch200BFF;
            await _waitDOMContentLoaded;
            //await Arguments.Page.WaitForSelectorAsync("[role='option']", new() { State = WaitForSelectorState.Attached });
            await Arguments.Page.Locator("[role='option']").Filter(new LocatorFilterOptions
             {
                 HasText = stilling // Replace with the text you're looking for
             }).First.ClickAsync();

            //await Arguments.Page.Locator("#react-select-3-option-0").ClickAsync();
            //await _createJoblogOccupation.First.ClickAsync();
            await _createJoblogSubmissionDeadline.FillAsync(DateTime.Now.AddDays(7).ToString("dd-MM-yyyy"));
            await _createJoblogWorktimeFulltime.ClickAsync();
            await _createJoblogCompanyname.FillAsync(virksomhedsnavn);
            await _createJoblogCompanyPostalCode.ClickAsync();
            await Arguments.Page.FillAsync(":focus", postnummer);
            await _waitCallResponseGetPostalDistricy200BFF;
            await _waitDOMContentLoaded;
            await Arguments.Page.Locator("[role='option']").Filter(new LocatorFilterOptions
            {
                HasText = postnummer // Replace with the text you're looking for
            }).First.ClickAsync();
            //await _createJoblogCompanyPostalCode.PressAsync("Enter");
            //await _createJoblogCompanyCity.FillAsync(by);
            await _createJoblogSearchStatusApplied.ClickAsync(); 
            await _createJoblogSubmissionDate.FillAsync(DateTime.Now.ToString("dd-MM-yyyy"));
            await _createJoblogApplicationTypePostedPosition.ClickAsync();
            await _createJoblogAppliedDigital.ClickAsync();
            /*await _createJoblogUploadJobAdFilePdf.ClickAsync();
            await _createJoblogUploadCvFilePdf.ClickAsync();
            await _createJoblogUploadJobApplicationFilePdf.ClickAsync();*/
            await _createJoblogSave.ClickAsync();
        });
    }

    public Task RedigerJoblogObligatoriskeFelter(string stilling = "kok", string dato = "22-6-2023", string timer = "10", string virksomhedsnavn = "Build a bear",
               string postnummer = "2300", string by = "Amager")
    {
        return Execute(async arguments =>
        {
            var firstEditButton = _joblogCardEditButtons.First;
            await firstEditButton.ClickAsync();
            await _updateJoblogOccupation.FillAsync(stilling);
            await _waitCallResponseOccupationSearch200BFF;
             await Arguments.Page.Locator("[role='option']").Filter(new LocatorFilterOptions
             {
                 HasText = stilling // Replace with the text you're looking for
             }).First.ClickAsync();
            await _updateJoblogSubmissionDeadline.FillAsync(dato);
            await _updateJoblogWorktimeParttime.ClickAsync();
            await _updateJoblogParttimeHoursPerWeek.FillAsync(timer);
            await _updateJoblogCompanyname.FillAsync(virksomhedsnavn);
            await _updateJoblogCompanyPostalCode.FillAsync(postnummer);
            await _waitCallResponseGetPostalDistricy200BFF;
            await _waitDOMContentLoaded;
            await Arguments.Page.Locator("[role='option']").Filter(new LocatorFilterOptions
            {
                HasText = postnummer // Replace with the text you're looking for
            }).First.ClickAsync();
            
            //await _updateJoblogCompanyCity.FillAsync(by);
            await _updateJoblogSearchStatusNotApplied.ClickAsync();
            await _updateJoblogSearchStatusApplied.ClickAsync();
            await _updateJoblogApplicationTypeUnsolicited.ClickAsync();
            await _updateJoblogAppliedPersonal.ClickAsync();
            await _updateJoblogSave.ClickAsync();
        });
    }
    public Task SletJobblog()
    {
        return Execute(async arguments =>
        {
            var firstEditButton = _joblogCardEditButtons.First;
            await firstEditButton.ClickAsync();
            await ClickAndWait(() => _updateJoblogDelete.ClickAsync());
        });
    }

    public Task OpretAndenAktivitetObligatoriskeFelter(string aktivitetsbeskrivelse = "kursus", string aktivitetsnavn = "drageflyver", string postnummer = "8250")
    {
        return Execute(async arguments =>
        {
            await _createLogOtherEntry.ClickAsync();
            await _createlogOtherEntryDescription.FillAsync(aktivitetsbeskrivelse);
            await _createlogOtherEntryName.FillAsync(aktivitetsnavn);
            await _createlogOtherEntryPostalCode.FillAsync(postnummer);
            await _waitCallResponseGetPostalDistricy200BFF;
            await _waitDOMContentLoaded;
            await Arguments.Page.Locator("[role='option']").Filter(new LocatorFilterOptions
            {
                HasText = postnummer // Replace with the text you're looking for
            }).First.ClickAsync();            
            //await _createlogOtherEntryPostalCode.PressAsync("Enter");
            await _createLogOtherEntrySave.ClickAsync();
        });
    }

    public Task RedigerAndenAktivitetObligatoriskeFelter(string aktivitetsbeskrivelse = "aktivitet", string aktivitetsnavn = "vandkandeføre", string postnummer = "2300",
                                      string by = "københavn s")
    {
        return Execute(async arguments =>
        {
            var firstElementEditButton = _joblogCardEditButtons.First;
            await firstElementEditButton.ClickAsync();
            await _updatelogOtherEntryDescription.FillAsync(aktivitetsbeskrivelse);
            await _updatelogOtherEntryName.FillAsync(aktivitetsnavn);
            await _createlogOtherEntryPostalCode.FillAsync(postnummer);
            await _waitCallResponseGetPostalDistricy200BFF;
            await _waitDOMContentLoaded;
            await Arguments.Page.Locator("[role='option']").Filter(new LocatorFilterOptions
            {
                HasText = postnummer // Replace with the text you're looking for
            }).First.ClickAsync();
            //await _createlogOtherEntryPostalCode.PressAsync("Enter");
            //await _createlogOtherEntryCity.FillAsync(by);
            await _createLogOtherEntrySave.ClickAsync();
        });
    }

    public Task SletAndenAktivitet()
    {
        return Execute(async arguments =>
        {
            var firstElementEditButton = _joblogCardEditButtons.First;
            await firstElementEditButton.ClickAsync();
            await ClickAndWait(() => _updateLogOtherEntryDelete.ClickAsync());
        });
    }

    //TODO rejsetidsberegner
    public Task Rejsetidsberegner()
    {
        return Execute(async arguments =>
        {

        });
    }
    public Task UpdaterStatusJoblogKort()
    {
        return Execute(async arguments =>
        {
            await _waitNetworkIdle;
            await _waitDOMContentLoaded;
            var firstElementInterview = _joblogCardStatusInterview.First;
            await firstElementInterview.ClickAsync();
            var firstElementNotApplied = _joblogCardStatusNotApplied.First;
            await firstElementNotApplied.ClickAsync();
            var firstElementApplied = _joblogCardStatusApplied.First;
            await firstElementApplied.ClickAsync();
            var firstMarkAsClosed = _joblogCardMarkAsClosed.First;
            await Arguments.Page.ClickCheckBoxLabelAsync(firstMarkAsClosed);
        });
    }
}