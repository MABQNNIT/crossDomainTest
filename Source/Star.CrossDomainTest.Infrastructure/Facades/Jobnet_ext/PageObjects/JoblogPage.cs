using Docker.DotNet.Models;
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
                                _createlogOtherEntryCity, _createLogOtherEntryCancel, _createLogOtherEntrySave, _updateLogOtherEntryDelete, _updateJoblogCancel,
                                _updateJoblogSave, _updateJoblogDelete, _updateJoblogOccupation, _updateJoblogSubmissionDeadline, _updateJoblogWorktimeFulltime,
                                _updateJoblogWorktimeParttime, _updateJoblogParttimeHoursPerWeek, _updateJoblogCompanyname, _updateJoblogCompanyPostalCode,
                                _updateJoblogCompanyCity, _updateJoblogSearchStatusNotApplied, _updateJoblogSearchStatusApplied, _updateJoblogSearchStatusInterview,
                                _updateJoblogSearchStatusCompleted, _updateJoblogApplicationTypePostedPosition, _updateJoblogApplicationTypeUnsolicited, 
                                _updateJoblogApplicationTypeNetwork, _updateJoblogAppliedDigital, _updateJoblogAppliedPersonal, _updateJoblogAppliedByPhone,
                                _updatelogOtherEntryDescription, _updatelogOtherEntryName, _updatelogOtherEntryPostalCode, _updatelogOtherEntryCity;

    public JoblogPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _createJoblog = Arguments.Page.GetByTestId("btn-opret-joblog");
        _createLogOtherEntry = Arguments.Page.GetByTestId("btn-opret-anden-aktvitet");

        //tilføj joblog
        _createJoblogCancel = Arguments.Page.GetByTestId("btn-opret-joblog-fortryd");
        _createJoblogSave = Arguments.Page.GetByTestId("btn-opret-joblog-gem");
            //Om jobbet
        _createJoblogOccupation = Arguments.Page.GetByTestId("input-opret-joblog-occupation");
        _createJoblogSubmissionDeadline = Arguments.Page.GetByTestId("input-opret-joblog-submissionDeadline");
        _createJoblogWorktimeFulltime = Arguments.Page.GetByTestId("input-opret-joblog-jobType-Fuldtid");
        _createJoblogWorktimeParttime = Arguments.Page.GetByTestId("input-opret-joblog-jobType-Deltid");
        _createJoblogParttimeHoursPerWeek = Arguments.Page.GetByTestId("input-opret-joblog-hoursPerWeek");
            //Om arbejdspladsen
        _createJoblogCompanyname = Arguments.Page.GetByTestId("input-opret-joblog-name");
        _createJoblogCompanyPostalCode = Arguments.Page.GetByTestId("input-opret-joblog-postal-code-and-city-companyPostalCode");
        _createJoblogCompanyCity = Arguments.Page.GetByTestId("input-opret-joblog-postal-code-and-city-companyCity");
            //Om din jobsøgning
                //Hvor langt er du med at søge dette job?
        _createJoblogSearchStatusNotApplied = Arguments.Page.GetByTestId("input-opret-joblog-searchStatus-IkkeSoegt");
        _createJoblogSearchStatusApplied = Arguments.Page.GetByTestId("input-opret-joblog-searchStatus-Soegt");
        _createJoblogSearchStatusInterview = Arguments.Page.GetByTestId("input-opret-joblog-searchStatus-Samtale");
        _createJoblogSearchStatusCompleted = Arguments.Page.GetByTestId("");
                //Hvordan fandt du jobbet?
        _createJoblogApplicationTypePostedPosition = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeFound-OpslaaetStilling");
        _createJoblogApplicationTypeUnsolicited = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeFound-Uopfordret");
        _createJoblogApplicationTypeNetwork = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeFound-GennemNetvaerk");
                //Hvordan søgte du jobbet?
        _createJoblogAppliedDigital = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeApplied-Digitalt");
        _createJoblogAppliedPersonal = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeApplied-Personligt");
        _createJoblogAppliedByPhone = Arguments.Page.GetByTestId("input-opret-joblog-applicationFormTypeApplied-Telefon");

        //rediger joblog
        _updateJoblogCancel = Arguments.Page.GetByTestId("btn-rediger-joblog-fortryd");
        _updateJoblogSave = Arguments.Page.GetByTestId("btn-rediger-joblog-gem");
        _updateJoblogDelete = Arguments.Page.GetByTestId("btn-rediger-joblog-slet");
            //Om jobbet
        _updateJoblogOccupation = Arguments.Page.GetByTestId("input-rediger-joblog-occupation");
        _updateJoblogSubmissionDeadline = Arguments.Page.GetByTestId("input-rediger-joblog-submissionDeadline");
        _updateJoblogWorktimeFulltime = Arguments.Page.GetByTestId("input-rediger-joblog-jobType-Fuldtid");
        _updateJoblogWorktimeParttime = Arguments.Page.GetByTestId("input-rediger-joblog-jobType-Deltid");
        _updateJoblogParttimeHoursPerWeek = Arguments.Page.GetByTestId("input-rediger-joblog-hoursPerWeek");
            //Om arbejdspladsen
        _updateJoblogCompanyname = Arguments.Page.GetByTestId("input-rediger-joblog-name");
        _updateJoblogCompanyPostalCode = Arguments.Page.GetByTestId("input-rediger-joblog-postal-code-and-city-companyPostalCode");
        _updateJoblogCompanyCity = Arguments.Page.GetByTestId("input-rediger-joblog-postal-code-and-city-companyCity");
            //Om din jobsøgning
                //Hvor langt er du med at søge dette job?
        _updateJoblogSearchStatusNotApplied = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-IkkeSoegt");
        _updateJoblogSearchStatusApplied = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-Soegt");
        _updateJoblogSearchStatusInterview = Arguments.Page.GetByTestId("input-rediger-joblog-searchStatus-Samtale");
        _updateJoblogSearchStatusCompleted = Arguments.Page.GetByTestId("");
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
        _createlogOtherEntryPostalCode = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-postal-code-and-city-postalCode");
        _createlogOtherEntryCity = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-postal-code-and-city-city");
        
        //rediger anden aktivitet  
        //Hvilken slags aktivitet er det?
        _updatelogOtherEntryDescription = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-description");
        //Om aktiviteten
        _updatelogOtherEntryName = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-name");
        _updatelogOtherEntryPostalCode = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-postal-code-and-city-postalCode");
        _updatelogOtherEntryCity = Arguments.Page.GetByTestId("input-rediger-anden-aktivitet-postal-code-and-city-city");
    }
}