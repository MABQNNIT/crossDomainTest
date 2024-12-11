using Microsoft.Playwright;
using Star.JobSearch.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobmatchPage : JobnetPageObjectWithMenuBase<DitJobmatchPage>
{
    private readonly ILocator _createOccupationJsjs, _updateOccupationJsjs, _deleteOccupationJsjs,
                               /*_confirmDeleteOkJSJS,*/ _updateEducationWithinSubjectYes, _updateEducationWithinSubjectNo,
                               _updateExperienceWithinSubjectYes, _updateExperienceWithinSubjectNo, _createOccupationField,
                               _createEducationWithinSubjectYes, _createEducationWithinSubjectNo, _createExperienceWithinSubjectYes,
                               _createExperienceWithinSubjectNo, _createExperienceYearOfExperienc, _createLatestYearOfWorkExperience, _createSaveOccupationJsjs,
                               _createCancelOccupationJsjs, _updateTermsOfEmploymentOrdinary, _updateWorkingHoursFulltime, _updateWorkingHoursParttime,
                               _updateStartOfEmploymentFast, _updateStartOfEmploymentAgreement, _updateFormOfEmploymentPermanent,
                               _updateFormOfEmploymentTimeLimited, _updateTermsOfEmployment, _updateSaveTermsOfEmployment, _updateCancelTermsOfEmployment,
                               _updateSaveOccupationJsjs, _updateCancelOccupationJsjs, _updateTermsOfEmploymentPensionersAndSeniors,
                               _updateLatestYearOfWorkExperience;

    public DitJobmatchPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Jeg søger job som
        _createOccupationJsjs = Arguments.Page.GetByTestId("btn-tilfoej-jsjs");
        _updateOccupationJsjs = Arguments.Page.GetByTestId("btn-rediger-jsjs");
        _deleteOccupationJsjs = Arguments.Page.GetByTestId("btn-slet-jsjs");

        //rediger-modal
        _updateEducationWithinSubjectYes = Arguments.Page.GetByTestId("input-rediger-jsjs-hasEducation-ja");
        _updateEducationWithinSubjectNo = Arguments.Page.GetByTestId("input-rediger-jsjs-hasEducation-nej");
        _updateExperienceWithinSubjectYes = Arguments.Page.GetByTestId("input-rediger-jsjs-hasWorkExperience-ja");
        _updateExperienceWithinSubjectNo = Arguments.Page.GetByTestId("input-rediger-jsjs-hasWorkExperience-nej");
        _updateLatestYearOfWorkExperience = Arguments.Page.GetByTestId("input-rediger-jsjs-yearLastUsed");
        _updateSaveOccupationJsjs = Arguments.Page.GetByTestId("btn-gem-jsjs-redigermodal");
        _updateCancelOccupationJsjs = Arguments.Page.GetByTestId("btn-fortryd-jsjs-redigermodal");
        //tilføj-model
        var createOccupationField = Arguments.Page.Locator("div[data-testid='input-tilfoej-jsjs-stillingsbetegnelse']");
        _createOccupationField = createOccupationField.Locator("input[type='text']");
        _createEducationWithinSubjectYes = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasEducation-ja");
        _createEducationWithinSubjectNo = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasEducation-nej");
        _createExperienceWithinSubjectYes = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasWorkExperience-ja");
        _createExperienceWithinSubjectNo = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasWorkExperience-nej");
        _createExperienceYearOfExperienc = Arguments.Page.GetByTestId("input-tilfoej-jsjs-yearsOfExperience");
        _createLatestYearOfWorkExperience = Arguments.Page.GetByTestId("input-tilfoej-jsjs-yearLastUsed");
        _createSaveOccupationJsjs = Arguments.Page.GetByTestId("btn-gem-jsjs-tilfoejmodal");
        _createCancelOccupationJsjs = Arguments.Page.GetByTestId("btn-fortryd-jsjs-tilfoejmodal");

        //Ansættelsesbetingelser
        _updateTermsOfEmployment = Arguments.Page.GetByTestId("btn-rediger-ansaettelsesbetingelser");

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

    public Task JegSoegerJobSom(string stillingsbetegnelse = "Maskinmester", string datoLaengdeAr = "2", string dato = "2023")
    {
        return Execute(async arguments =>
        {
            await TilfoejJsjs(stillingsbetegnelse, datoLaengdeAr, dato);
            await RedigerJsjs();
            await SletJsjs();
        });
    }

    private Task TilfoejJsjs(string stillingsbetegnelse, string datoLaengdeAr, string dato)
    {
        return Execute(async arguments =>
        {
            await _createOccupationJsjs.ClickAsync();
            await _createOccupationField.FillAsync(stillingsbetegnelse);
            await _createEducationWithinSubjectYes.ClickAsync();
            await _createExperienceWithinSubjectYes.ClickAsync();
            await _createExperienceYearOfExperienc.FillAsync(datoLaengdeAr);
            await _createLatestYearOfWorkExperience.FillAsync(dato);
            await _createSaveOccupationJsjs.ClickAsync();
        });
    }

    private Task RedigerJsjs()
    {
        return Execute(async arguments =>
        {
            await _updateOccupationJsjs.ClickAsync();
            await _updateEducationWithinSubjectNo.ClickAsync();
            await _updateExperienceWithinSubjectNo.ClickAsync();
            await _updateSaveOccupationJsjs.ClickAsync();
        });
    }

    private Task SletJsjs()
    {
        return Execute(async arguments =>
        {
            await ClickAndWait(() => _deleteOccupationJsjs.ClickAsync());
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

    public async Task TjekSynligeAnsættelsesbetingelser(params JobConditionTypeCodeList[] conditions)
    {
        foreach (JobConditionTypeCodeList condition in conditions)
        {
            string id = $"text-ansaettelsbetingelser-{(int)condition}";
            ILocator element = Arguments.Page.GetByTestId(id);
            bool isVisible = await element.IsVisibleAsync();
            if (isVisible)
            {
                return;
            }
        }
        throw new Exception($"No visible conditions found {conditions}");
    }
}