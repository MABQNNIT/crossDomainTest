using Microsoft.Playwright;
using NUnit.Framework;
using Star.JobSearch.CodeLists;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobmatchPage : JobnetPageObjectWithMenuBase<DitJobmatchPage>
{
    private readonly ILocator _createOccupationJsjs, _updateOccupationJsjs, _deleteOccupationJsjs,
                               _confirmDeleteOkJsjs, _updateEducationWithinSubjectYes, _updateEducationWithinSubjectNo,
                               _updateExperienceWithinSubjectYes, _updateExperienceWithinSubjectNo, _createOccupationField,
                               _createEducationWithinSubjectYes, _createEducationWithinSubjectNo, _createExperienceWithinSubjectYes,
                               _createExperienceWithinSubjectNo, _createExperienceYearOfExperience, _createLatestYearOfWorkExperience, _createSaveOccupationJsjs,
                               _createCancelOccupationJsjs, _updateTermsOfEmploymentOrdinary, _updateWorkingHoursFulltime, _updateWorkingHoursParttime,
                               _updateStartOfEmploymentFast, _updateStartOfEmploymentAgreement, _updateFormOfEmploymentPermanent, _updateLatestYearOfWorkExperience,
                               _updateFormOfEmploymentTimeLimited, _updateTermsOfEmployment, _updateSaveTermsOfEmployment, _updateCancelTermsOfEmployment,
                               _updateSaveOccupationJsjs, _updateCancelOccupationJsjs, _updateTermsOfEmploymentPensionersAndSeniors, _selectSiblingLabelPartTime,
                               _selectSiblingLabelEmploymentAgreement, _selectSiblingLabelFormOfEmploymentTimeLimited, _selectSiblingLabeTermsOfEmploymentPensionersAndSeniors
                               ,_toastCloseButton, _selectSiblingLabelFullTime, _selectSiblingLabelEmploymentFast, _selectSiblingLabelFormOfEmploymentPermanent
                               , _selectSiblingLabeTermsOfEmploymentOrdinary;

    private readonly Task      _waitNetworkIdle, _waitDOMContentLoaded, _waitCallResponse200BFF, _waitForSelectorcreateExperienceYearOfExperienceActive;


    public DitJobmatchPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Jeg søger job som
        _createOccupationJsjs = Arguments.Page.GetByTestId("btn-tilfoej-jsjs");
        _updateOccupationJsjs = Arguments.Page.Locator("[data-testid^='btn-rediger-jsjs-']");
        _deleteOccupationJsjs = Arguments.Page.Locator("[data-testid^='btn-slet-jsjs-']");
        _confirmDeleteOkJsjs = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Ja" });

        //rediger-modal
        _updateEducationWithinSubjectYes = Arguments.Page.GetByTestId("input-rediger-jsjs-hasEducation-ja");
        _updateEducationWithinSubjectNo = Arguments.Page.GetByTestId("input-rediger-jsjs-hasEducation-nej");
        _updateExperienceWithinSubjectYes = Arguments.Page.GetByTestId("input-rediger-jsjs-hasWorkExperience-ja");
        _updateExperienceWithinSubjectNo = Arguments.Page.GetByTestId("input-rediger-jsjs-hasWorkExperience-nej");
        _updateLatestYearOfWorkExperience = Arguments.Page.GetByTestId("input-rediger-jsjs-yearLastUsed");
        _updateSaveOccupationJsjs = Arguments.Page.GetByTestId("btn-gem-jsjs-redigermodal");
        _updateCancelOccupationJsjs = Arguments.Page.GetByTestId("btn-fortryd-jsjs-redigermodal");
        //tilføj-model
        var createOccupationField = Arguments.Page.GetByTestId("input-tilfoej-jsjs-stillingsbetegnelse");
        _createOccupationField = createOccupationField.GetByRole(AriaRole.Combobox);
        _createEducationWithinSubjectYes = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasEducation-ja");
        _createEducationWithinSubjectNo = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasEducation-nej");
        _createExperienceWithinSubjectYes = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasWorkExperience-ja");
        _createExperienceWithinSubjectNo = Arguments.Page.GetByTestId("input-tilfoej-jsjs-hasWorkExperience-nej");
        _createExperienceYearOfExperience = Arguments.Page.GetByTestId("input-tilfoej-jsjs-yearsOfExperience");
        _createLatestYearOfWorkExperience = Arguments.Page.GetByTestId("input-tilfoej-jsjs-yearLastUsed");
        _createSaveOccupationJsjs = Arguments.Page.GetByTestId("btn-gem-jsjs-tilfoejmodal");
        _createCancelOccupationJsjs = Arguments.Page.GetByTestId("btn-fortryd-jsjs-tilfoejmodal");

        //Ansættelsesbetingelser
        _updateTermsOfEmployment = Arguments.Page.GetByTestId("btn-rediger-ansaettelsesbetingelser");

        //rediger-modal
        _updateWorkingHoursFulltime = Arguments.Page.GetByTestId("input-fuldtid-redigermodal");
        _updateWorkingHoursParttime = Arguments.Page.GetByTestId("input-deltid-redigermodal");
        _selectSiblingLabelPartTime = _updateWorkingHoursParttime.Locator("xpath=following-sibling::label");
        _selectSiblingLabelFullTime = _updateWorkingHoursFulltime.Locator("xpath=following-sibling::label");
        _updateStartOfEmploymentFast = Arguments.Page.GetByTestId("input-hurtigst-muligt-redigermodal");
        _updateStartOfEmploymentAgreement = Arguments.Page.GetByTestId("input-efter-aftale-redigermodal");
        _selectSiblingLabelEmploymentAgreement = _updateStartOfEmploymentAgreement.Locator("xpath=following-sibling::label");
        _selectSiblingLabelEmploymentFast = _updateStartOfEmploymentFast.Locator("xpath=following-sibling::label");
        _updateFormOfEmploymentPermanent = Arguments.Page.GetByTestId("input-fastansaettelse-redigermodal");
        _updateFormOfEmploymentTimeLimited = Arguments.Page.GetByTestId("input-tidsbegraenset-redigermodal");
        _selectSiblingLabelFormOfEmploymentPermanent = _updateFormOfEmploymentPermanent.Locator("xpath=following-sibling::label");
        _selectSiblingLabelFormOfEmploymentTimeLimited = _updateFormOfEmploymentTimeLimited.Locator("xpath=following-sibling::label");
        _updateTermsOfEmploymentOrdinary = Arguments.Page.GetByTestId("input-almindelige-betingelser-redigermodal");
        _updateTermsOfEmploymentPensionersAndSeniors = Arguments.Page.GetByTestId("input-job-til-efterloennere-seniorer-redigermodal");
        _selectSiblingLabeTermsOfEmploymentOrdinary = _updateTermsOfEmploymentOrdinary.Locator("xpath=following-sibling::label");
        _selectSiblingLabeTermsOfEmploymentPensionersAndSeniors = _updateTermsOfEmploymentPensionersAndSeniors.Locator("xpath=following-sibling::label");
        _updateSaveTermsOfEmployment = Arguments.Page.GetByTestId("btn-gem-ansaettelsesbetingelser-redigermodal");
        _updateCancelTermsOfEmployment = Arguments.Page.GetByTestId("btn-fortryd-ansaettelsesbetingelser-redigermodal");

        //waits
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponse200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/OccupationSearch?searchString") && response.Status == 200);
        _waitForSelectorcreateExperienceYearOfExperienceActive = Arguments.Page.WaitForSelectorAsync($"#input-tilfoej-jsjs-yearsOfExperience", new() { State = WaitForSelectorState.Visible});

        //Toast luk
        _toastCloseButton = Arguments.Page.Locator("button[class='toast-close']");
    }

    public Task TilfoejRedigerSletJegSoegerJobSom(string stillingsbetegnelse = "bager", string datoLaengdeAr = "2", string dato = "2023")
    {
        return Execute(async arguments =>
        {
            await TilfoejJsjs(stillingsbetegnelse, datoLaengdeAr, dato);
            await RedigerJsjs();
            await SletJsjs();
        });
    }

    public Task SletAlleJsjs()
    {
        return Execute(async arguments =>
        {
            await _waitNetworkIdle;
            var allJsjsElements = await _deleteOccupationJsjs.AllAsync();
            for (var i = 0; i < allJsjsElements.Count; i++)
            {
                await allJsjsElements[i].ClickAsync();
                await _confirmDeleteOkJsjs.ClickAsync();
                await _toastCloseButton.IsVisibleAsync();
                await _toastCloseButton.ClickAsync();
            }

        });
    }

    private Task TilfoejJsjs(string stillingsbetegnelse, string datoLaengdeAr, string dato)
    {
        return Execute(async (arguments) =>
        {
            await _createOccupationJsjs.ClickAsync();
            await _createOccupationField.FillAsync(stillingsbetegnelse);
            await _waitCallResponse200BFF;
            await _waitNetworkIdle;
            await _createOccupationField.PressAsync("Enter");
            await _createEducationWithinSubjectYes.ClickAsync();
            await _createExperienceWithinSubjectYes.ClickAsync();
            await _createExperienceYearOfExperience.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await _createExperienceYearOfExperience.FillAsync(datoLaengdeAr);
            await _createLatestYearOfWorkExperience.FillAsync(dato);
            await _createSaveOccupationJsjs.ClickAsync();
            await _toastCloseButton.IsVisibleAsync();
            await _toastCloseButton.ClickAsync();
        });
    }

    private Task RedigerJsjs()
    {
        return Execute(async arguments =>
        {
            var firstElementUpdateOccupation = _updateOccupationJsjs.First;
            await firstElementUpdateOccupation.ClickAsync();
            await _updateEducationWithinSubjectNo.ClickAsync();
            await _updateExperienceWithinSubjectNo.ClickAsync();
            await _updateSaveOccupationJsjs.ClickAsync();
            await _toastCloseButton.IsVisibleAsync();
            await _toastCloseButton.ClickAsync();
        });
    }

    //Dette er midlertidig løsning
    private Task SletJsjs()
    {
        return Execute(async arguments =>
        {
            var firstElementdeleteOccupation = _deleteOccupationJsjs.First;
            await firstElementdeleteOccupation.ClickAsync();
            await _confirmDeleteOkJsjs.ClickAsync();
            await _toastCloseButton.IsVisibleAsync();
            await _toastCloseButton.ClickAsync();
        });
    }



    ///Dette er den rigtige funktion når funktionaliteten er rettet til på JSJS
    //private Task SletJsjs()
    //{
    //    var firstDeleteButtonOccupationJsjs = _deleteOccupationJsjs.First;


    //    return Execute(async arguments =>
    //    {
    //        await ClickAndWait(() => firstDeleteButtonOccupationJsjs.ClickAsync());
    //    });
    //}

    public Task RedigerAnsaettelsesbetingelser()
    {
        return Execute(async arguments =>
        {

            await _updateTermsOfEmployment.ClickAsync();

            await EnsureChecked(_selectSiblingLabelFullTime);
            await EnsureChecked(_selectSiblingLabelEmploymentFast);
            await EnsureChecked(_selectSiblingLabelFormOfEmploymentPermanent);
            await EnsureChecked(_selectSiblingLabeTermsOfEmploymentOrdinary);

            await _updateSaveTermsOfEmployment.ClickAsync();

            await Task.Delay(3000);
        });
    }

    private async Task EnsureChecked(ILocator checkbox)
    {
        if (!await checkbox.IsCheckedAsync())
            await checkbox.CheckAsync();
    }
   

    public async Task TjekSynligeAnsættelsesbetingelser(params JobConditionTypeCodeList[] conditions)
    {
        foreach (JobConditionTypeCodeList condition in conditions)
        {
            string id = $"text-ansaettelsesbetingelser-{condition.ToString("G")}";
            ILocator element = Arguments.Page.GetByTestId(id);
            bool isVisible = await element.IsVisibleAsync();
            if (isVisible)
            {
                return;
            }
        }
        Assert.Fail($"Ansættelsesbetingelser er ikke tilstede [{string.Join(",", conditions)}]");
    }
}