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
                                _updatelogOtherEntryDescription, _updatelogOtherEntryName, _updatelogOtherEntryPostalCode, _updatelogOtherEntryCity, _joblogCardEdit,
                                _joblogCardMarkAsClosed, _joblogCardStatusNotApplied, _joblogCardStatusApplied, _joblogCardStatusInterview, _createJoblogUploadJobAdFilePdf,
                                _createJoblogUploadCvFilePdf, _createJoblogUploadJobApplicationFilePdf, _createLogOtherEntryStatusCompleted;

    public JoblogPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _createJoblog = Arguments.Page.GetByTestId("btn-opret-joblog");
        _createLogOtherEntry = Arguments.Page.GetByTestId("btn-opret-anden-aktvitet");

        //tilføj joblog
        _createJoblogCancel = Arguments.Page.GetByTestId("btn-opret-joblog-fortryd");
        _createJoblogSave = Arguments.Page.GetByTestId("btn-opret-joblog-gem");
        //Om jobbet
        var createJoblogOccupation = Arguments.Page.Locator("div[data-testid='input-opret-joblog-occupation']");
        _createJoblogOccupation = createJoblogOccupation.Locator("input[type='text']");
        var createJoblogSubmissionDeadline = Arguments.Page.Locator("div[data-testid='input-opret-joblog-submissionDeadline']");
        _createJoblogSubmissionDeadline = createJoblogSubmissionDeadline.Locator("input[type='text']");
        var createJoblogSubmissionDate = Arguments.Page.Locator("div[data-testid='input-opret-joblog-submissionDate']");
        _createJoblogSubmissionDate = createJoblogSubmissionDate.Locator("input[type='text']");

        //_createJoblogSubmissionDate = Arguments.Page.GetByTestId("input-opret-joblog-submissionDate");

        _createJoblogWorktimeFulltime = Arguments.Page.GetByTestId("input-opret-joblog-jobType-Fuldtid");
        _createJoblogWorktimeParttime = Arguments.Page.GetByTestId("input-opret-joblog-jobType-Deltid");
        _createJoblogParttimeHoursPerWeek = Arguments.Page.GetByTestId("input-opret-joblog-hoursPerWeek");
        //Om arbejdspladsen
        _createJoblogCompanyname = Arguments.Page.GetByTestId("input-opret-joblog-name");
        var createJoblogCompanyPostalCode = Arguments.Page.Locator("div[data-testid='input-opret-joblog-virksomhed-postnummer']");
        _createJoblogCompanyPostalCode = createJoblogCompanyPostalCode.Locator("input[type='text']");
        _createJoblogCompanyCity = Arguments.Page.GetByTestId("input-opret-joblog-virksomhed-by");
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
        var updateJoblogOccupation = Arguments.Page.Locator("div[data-testid='input-rediger-joblog-occupation']");
        _updateJoblogOccupation = updateJoblogOccupation.Locator("input[type='text']");

        var updateJoblogSubmissionDeadline = Arguments.Page.Locator("div[data-testid='input-rediger-joblog-submissionDeadline']");
        _updateJoblogSubmissionDeadline = updateJoblogSubmissionDeadline.Locator("input[type='text']");

        //_updateJoblogSubmissionDeadline = Arguments.Page.GetByTestId("input-rediger-joblog-submissionDeadline");


        _updateJoblogWorktimeFulltime = Arguments.Page.GetByTestId("input-rediger-joblog-jobType-Fuldtid");
        _updateJoblogWorktimeParttime = Arguments.Page.GetByTestId("input-rediger-joblog-jobType-Deltid");
        _updateJoblogParttimeHoursPerWeek = Arguments.Page.GetByTestId("input-rediger-joblog-hoursPerWeek");
        //Om arbejdspladsen
        _updateJoblogCompanyname = Arguments.Page.GetByTestId("input-rediger-joblog-name");
        var updateJoblogCompanyPostalCode = Arguments.Page.Locator("div[data-testid='input-opret-joblog-virksomhed-postnummer']");
        _updateJoblogCompanyPostalCode = updateJoblogCompanyPostalCode.Locator("input[type='text']");
        _updateJoblogCompanyCity = Arguments.Page.GetByTestId("input-opret-joblog-virksomhed-by");

        //var updateJoblogCompanyCity = Arguments.Page.Locator("div[data-testid='input-opret-joblog-virksomhed-by']");
        //_updateJoblogCompanyCity = updateJoblogCompanyCity.Locator("input[type='text']");
        
        //Om din jobsøgning
        //Hvor langt er du med at søge dette job?
        _updateJoblogSearchStatusNotApplied = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-IkkeSoegt");
        _updateJoblogSearchStatusApplied = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-Soegt");
        _updateJoblogSearchStatusInterview = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-Samtale");
        _updateJoblogSearchStatusCompleted = Arguments.Page.GetByTestId("input-joblog-status-afsluttet");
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
        var createlogOtherEntryPostalCode = Arguments.Page.Locator("div[data-testid='input-opret-anden-aktivitet-postnummer']");
        _createlogOtherEntryPostalCode = createlogOtherEntryPostalCode.Locator("input[type='text']");
        var createlogOtherEntryCity = Arguments.Page.Locator("div[data-testid='input-opret-anden-aktivitet-by']");
        _createlogOtherEntryCity = createlogOtherEntryCity.Locator("input[type='text']");
        _createLogOtherEntryStatusCompleted = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-status-afsluttet");

        //rediger anden aktivitet  
        //Hvilken slags aktivitet er det?
        _updatelogOtherEntryDescription = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-description");
        //Om aktiviteten
        _updatelogOtherEntryName = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-name");
        //_updatelogOtherEntryPostalCode = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-postal-code-and-city-postalCode");
        var updatelogOtherEntryPostalCode = Arguments.Page.Locator("div[data-testid='input-rediger-anden-aktivitet-postal-code-and-city-postalCode']");
        _updatelogOtherEntryPostalCode = updatelogOtherEntryPostalCode.Locator("input[type='text']");
        //_updatelogOtherEntryCity = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-postal-code-and-city-city");
        var updatelogOtherEntryCity = Arguments.Page.Locator("div[data-testid='input-rediger-anden-aktivitet-postal-code-and-city-city']");
        _updatelogOtherEntryCity = updatelogOtherEntryCity.Locator("input[type='text']");

        //joblog card
        _joblogCardEdit = Arguments.Page.GetByTestId("btn-joblogcard-rediger");
        _joblogCardMarkAsClosed = Arguments.Page.GetByTestId("input-joblogcard-status-afsluttet");
        _joblogCardStatusNotApplied = Arguments.Page.GetByTestId("input-joblogcard-status-ikke-soegt");
        _joblogCardStatusApplied = Arguments.Page.GetByTestId("input-joblogcard-status-soegt");
        _joblogCardStatusInterview = Arguments.Page.GetByTestId("input-joblogcard-status-samtale");
    }

    public Task OpretJoblogObligatoriskeFelterOgFiler(string stilling = "bager", string dato = "25-10-2024", string virksomhedsnavn = "Novo", string postnummer = "8000",
                            string by = "aarhus", string ansøgningsdato = "04-04-2024")
    {
        return Execute(async arguments =>
        {
            await _createJoblog.ClickAsync();
            await _createJoblogOccupation.FillAsync(stilling);
            await _createJoblogOccupation.PressAsync("Enter");
            await _createJoblogSubmissionDeadline.FillAsync(dato);
            await _createJoblogWorktimeFulltime.ClickAsync();
            await _createJoblogCompanyname.FillAsync(virksomhedsnavn);
            await _createJoblogCompanyPostalCode.FillAsync(postnummer);
            await _createJoblogCompanyPostalCode.PressAsync("Enter");
            await _createJoblogCompanyCity.FillAsync(by);
            await _createJoblogSearchStatusApplied.ClickAsync();
            await _createJoblogSubmissionDate.FillAsync(ansøgningsdato);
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
            await _joblogCardEdit.ClickAsync();
            await _updateJoblogOccupation.FillAsync(stilling);
            await _updateJoblogOccupation.PressAsync("Enter");
            await _updateJoblogSubmissionDeadline.FillAsync(dato);
            await _updateJoblogWorktimeParttime.ClickAsync();
            await _updateJoblogParttimeHoursPerWeek.FillAsync(timer);
            await _updateJoblogCompanyname.FillAsync(virksomhedsnavn);
            await _updateJoblogCompanyPostalCode.FillAsync(postnummer);
            await _updateJoblogCompanyCity.FillAsync(by);
            await _updateJoblogSearchStatusNotApplied.ClickAsync();
            await _updateJoblogApplicationTypeUnsolicited.ClickAsync();
            await _updateJoblogAppliedPersonal.ClickAsync();
            await _updateJoblogSave.ClickAsync();
        });
    }
    public Task SletJobblog()
    {
        return Execute(async arguments =>
        {
            await _joblogCardEdit.ClickAsync();
            await ClickAndWait(() => _updateJoblogDelete.ClickAsync());
        });
    }

    public Task OpretAndenAktivitetObligatoriskeFelter(string aktivitetsbeskrivelse = "kursus", string aktivitetsnavn = "drageflyver", string postnummer = "8250",
                                    string by = "Egaa")
    {
        return Execute(async arguments =>
        {
            await _createLogOtherEntry.ClickAsync();
            await _createlogOtherEntryDescription.FillAsync(aktivitetsbeskrivelse);
            await _createlogOtherEntryName.FillAsync(aktivitetsnavn);
            await _createlogOtherEntryPostalCode.FillAsync(postnummer);
            await _createlogOtherEntryCity.FillAsync(by);
            await _createLogOtherEntrySave.ClickAsync();
        });
    }

    public Task RedigerAndenAktivitetObligatoriskeFelter(string aktivitetsbeskrivelse = "aktivitet", string aktivitetsnavn = "vandkandeføre", string postnummer = "2300",
                                      string by = "københavn s")
    {
        return Execute(async arguments =>
        {
            await _joblogCardEdit.ClickAsync();
            await _updatelogOtherEntryDescription.FillAsync(aktivitetsbeskrivelse);
            await _updatelogOtherEntryName.FillAsync(aktivitetsnavn);
            await _updatelogOtherEntryPostalCode.FillAsync(postnummer);
            await _updatelogOtherEntryCity.FillAsync(by);
            await _createLogOtherEntrySave.ClickAsync();
        });
    }

    public Task SletAndenAktivitet()
    {
        return Execute(async arguments =>
        {
            await _joblogCardEdit.ClickAsync();
            await ClickAndWait(() => _updateLogOtherEntryDelete.ClickAsync());
        });
    }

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
            await _joblogCardStatusInterview.ClickAsync();
            await _joblogCardStatusNotApplied.ClickAsync();
            await _joblogCardMarkAsClosed.ClickAsync();
            await _joblogCardStatusApplied.ClickAsync();
        });
    }

    public Task KalenderOversigtSoegteJob()
    {
        return Execute(async arguments =>
        {
            //tjek at den joblog vi har oprettet (og har status søgt) vises i kalenderen den dag stillingen er søgt.
            //herefter indsæt trin som tager os tilbage til jobloggen
        });
    }

}