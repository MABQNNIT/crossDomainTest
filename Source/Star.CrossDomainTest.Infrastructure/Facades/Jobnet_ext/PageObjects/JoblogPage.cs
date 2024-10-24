using Docker.DotNet.Models;
using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class JoblogPage : JobnetPageObjectWithMenuBase<JoblogPage>
{
    private readonly ILocator _createJoblog, _createLogOtherActivities, _createJoblogOccupation, _createJoblogSubmissionDeadline, _createJoblogWorktimeFulltime,
                                _createJoblogWorktimeParttime, _createJoblogParttimeHoursPerWeek, _createJoblogCompanyname, _createJoblogCompanyPostalCode,
                                _createJoblogCompanyCity, _createJoblogSearchStatusNotApplied, _createJoblogSearchStatusApplied, _createJoblogSearchStatusInterview,
                                _createJoblogSearchStatusCompleted, _createJoblogApplicationTypePostedPosition, _createJoblogApplicationTypeUnsolicited,
                                _createJoblogApplicationTypeNetwork, _createJoblogAppliedDigital, _createJoblogAppliedPersonal, _createJoblogAppliedByPhone,
                                _createJoblogCancel, _createJoblogSave, _createlogOtherEntryDescription, _createlogOtherEntryName, _createlogOtherEntryPostalCode,
                                _createlogOtherEntryCity;

    public JoblogPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _createJoblog = Arguments.Page.GetByTestId("btn-opret-joblog");
        _createLogOtherActivities = Arguments.Page.GetByTestId("btn-opret-anden-aktvitet");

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

        //Tilføj anden aktivitet

            //Hvilken slags aktivitet er det?
        _createlogOtherEntryDescription = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-description");
            //Om aktiviteten
        _createlogOtherEntryName = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-name");
        _createlogOtherEntryPostalCode = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-postal-code-and-city-postalCode");
        _createlogOtherEntryCity = Arguments.Page.GetByTestId("input-opret-anden-aktivitet-postal-code-and-city-city");
    }
}