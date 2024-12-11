using Microsoft.Playwright;
using Star.JobSearch.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobmatchPage : JobnetPageObjectWithMenuBase<DitJobmatchPage>
{
    private readonly ILocator _createOccupationJSJS, _updateOccupationJSJS, _deleteOccupationJSJS,
                               /*_confirmDeleteOkJSJS,*/ _updateEducationWithinSubjectYes, _updateEducationWithinSubjectNo,
                               _updateExperienceWithinSubjectYes, _updateExperienceWithinSubjectNo, _createOccupationField,
                               _createEducationWithinSubjectYes, _createEducationWithinSubjectNo, _createExperienceWithinSubjectYes,
                               _createExperienceWithinSubjectNo, _createExperienceYearOfExperienc, _createLatestYearOfWorkExperience, _createSaveOccupationJSJS,
                               _createCancelOccupationJSJS, _updateTermsOfEmploymentOrdinary, _updateWorkingHoursFulltime, _updateWorkingHoursParttime,
                               _updateStartOfEmploymentFast, _updateStartOfEmploymentAgreement, _updateFormOfEmploymentPermanent,
                               _updateFormOfEmploymentTimeLimited, _updateTermsOfEmployment, _updateSaveTermsOfEmployment, _updateCancelTermsOfEmployment,
                               _updateSaveOccupationJSJS, _updateCancelOccupationJSJS, _updateTermsOfEmploymentPensionersAndSeniors,
                               _updateLatestYearOfWorkExperience, _WeeklyWorkingHoursFulltime, _EmploymentStart, _EmploymentType, _EmploymentConditions;

    public DitJobmatchPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Jeg søger job som
        _createOccupationJSJS = Arguments.Page.GetByTestId("btn-tilfoej-jsjs");
        _updateOccupationJSJS = Arguments.Page.GetByTestId("btn-rediger-jsjs");
        _deleteOccupationJSJS = Arguments.Page.GetByTestId("btn-slet-jsjs");

        //rediger-modal
        _updateEducationWithinSubjectYes = Arguments.Page.GetByTestId("input-rediger-jsjs-hasEducation-ja");
        _updateEducationWithinSubjectNo = Arguments.Page.GetByTestId("input-rediger-jsjs-hasEducation-nej");
        _updateExperienceWithinSubjectYes = Arguments.Page.GetByTestId("input-rediger-jsjs-hasWorkExperience-ja");
        _updateExperienceWithinSubjectNo = Arguments.Page.GetByTestId("input-rediger-jsjs-hasWorkExperience-nej");
        _updateLatestYearOfWorkExperience = Arguments.Page.GetByTestId("input-rediger-jsjs-yearLastUsed");
        _updateSaveOccupationJSJS = Arguments.Page.GetByTestId("btn-gem-jsjs-redigermodal");
        _updateCancelOccupationJSJS = Arguments.Page.GetByTestId("btn-fortryd-jsjs-redigermodal");
        //tilføj-model
        var createOccupationField = Arguments.Page.Locator("div[data-testid='input-tilfoej-jsjs-stillingsbetegnelse']");
            _createOccupationField = createOccupationField.Locator("input[type='text']");
        _createEducationWithinSubjectYes = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasEducation-ja");
        _createEducationWithinSubjectNo = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasEducation-nej");
        _createExperienceWithinSubjectYes = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasWorkExperience-ja");
        _createExperienceWithinSubjectNo = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasWorkExperience-nej");
        _createExperienceYearOfExperienc = Arguments.Page.GetByTestId("input-tilfoej-jsjs-yearsOfExperience");
        _createLatestYearOfWorkExperience = Arguments.Page.GetByTestId("input-tilfoej-jsjs-yearLastUsed");
        _createSaveOccupationJSJS = Arguments.Page.GetByTestId("btn-gem-jsjs-tilfoejmodal");
        _createCancelOccupationJSJS = Arguments.Page.GetByTestId("btn-fortryd-jsjs-tilfoejmodal");

        //Ansættelsesbetingelser
        _updateTermsOfEmployment = Arguments.Page.GetByTestId("btn-rediger-ansaettelsesbetingelser");
        
        _weeklyWorkingHoursFulltime = Arguments.Page.GetByTestId($"text-ansaettelsesbetingelser-arbejdstid-{(int)JobConditionTypeCodeList.Fuldtid}");
        _weeklyWorkingHoursParttime = Arguments.Page.GetByTestId($"text-ugentlig-arbejdstid-{(int)JobConditionTypeCodeList.Deltid}");
        _employmentStart = Arguments.Page.GetByTestId("text-");
        _employmentType = Arguments.Page.GetByTestId("text-");
        _employmentConditions = Arguments.Page.GetByTestId("text-");


        //rediger-modal
        _updateWorkingHoursFulltime = Arguments.Page.GetByTestId("input-fuldtid-redigermodal");
        _updateWorkingHoursParttime = Arguments.Page.GetByTestId("input-deltid-redigermodal");
        _updateStartOfEmploymentFast = Arguments.Page.GetByTestId("input-hurtigst-muligt-redigermodal");
        _updateStartOfEmploymentAgreement = Arguments.Page.GetByTestId("input-efter-aftale-redigermodal");
        _updateFormOfEmploymentPermanent = Arguments.Page.GetByTestId("input-fastansaettelse-redigermodal");
        _updateFormOfEmploymentTimeLimited = Arguments.Page.GetByTestId("input-tidsbegraenset-redigermodal");
        _updateTermsOfEmploymentOrdinary = Arguments.Page.GetByTestId("input-almindelige-betingelser-redigermodal");
        _updateTermsOfEmploymentPensionersAndSeniors = Arguments.Page.GetByTestId("input-job-til-efterloennere-seniorer-redigermodal");
        _updateSaveTermsOfEmployment = Arguments.Page.GetByTestId("btn-gem-ansaettelsesbetingelser-redigermodal");
        _updateCancelTermsOfEmployment = Arguments.Page.GetByTestId("btn-fortryd-ansaettelsesbetingelser-redigermodal");
    }

    public Task JegSoegerJobSom(string Stillingsbetegnelse = "Maskinmester", string DatoLaengdeAr = "2", string Dato = "2023")
    {
        return Execute(async arguments =>
        {
            await TilfoejJSJS(Stillingsbetegnelse, DatoLaengdeAr, Dato);
            await RedigerJSJS();
            await SletJSJS();
        });
    }

    private Task TilfoejJSJS(string Stillingsbetegnelse, string DatoLaengdeAr, string Dato)
    {
        return Execute(async arguments =>
        {
            await _createOccupationJSJS.ClickAsync();
            await _createOccupationField.FillAsync(Stillingsbetegnelse);
            await _createEducationWithinSubjectYes.ClickAsync();
            await _createExperienceWithinSubjectYes.ClickAsync();
            await _createExperienceYearOfExperienc.FillAsync(DatoLaengdeAr);
            await _createLatestYearOfWorkExperience.FillAsync(Dato);
            await _createSaveOccupationJSJS.ClickAsync();
        });
    }

    private Task RedigerJSJS()
    {
        return Execute(async arguments =>
        {
            await _updateOccupationJSJS.ClickAsync();
            await _updateEducationWithinSubjectNo.ClickAsync();
            await _updateExperienceWithinSubjectNo.ClickAsync();
            await _updateSaveOccupationJSJS.ClickAsync();
        });
    }

    private Task SletJSJS()
    {
        return Execute(async arguments =>
        {
            await ClickAndWait(() => _deleteOccupationJSJS.ClickAsync());
        });
    }

    public Task Ansaettelsesbetingelser()
    {
        return Execute(async arguments =>
        {
            await UdfyldAnsaettelsesbetingelser();
            await RedigerAnsaettelsesbetingelser();
        });
    }

    private Task UdfyldAnsaettelsesbetingelser()
    {
        return Execute(async arguments =>
        {
            await _updateTermsOfEmployment.ClickAsync();
            await _updateWorkingHoursFulltime.ClickAsync();
            await _updateStartOfEmploymentFast.ClickAsync();
            await _updateFormOfEmploymentPermanent.ClickAsync();
            await _updateTermsOfEmploymentOrdinary.ClickAsync();
            await _updateSaveTermsOfEmployment.ClickAsync();
        });
    }

    private Task RedigerAnsaettelsesbetingelser()
    {
        return Execute(async arguments =>
        {
            await _updateTermsOfEmployment.ClickAsync();
            await _updateWorkingHoursParttime.ClickAsync();
            await _updateStartOfEmploymentAgreement.ClickAsync();
            await _updateFormOfEmploymentTimeLimited.ClickAsync();
            await _updateTermsOfEmploymentPensionersAndSeniors.ClickAsync();
            await _updateSaveTermsOfEmployment.ClickAsync();
        });
    }
}