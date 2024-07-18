using Microsoft.Playwright;
using Star.Ydelsesudstilling.ClientApi.V1.Arbejdsmarkedsbalance;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class DitJobmatchPage : JobnetPageObjectWithMenuBase<DitJobmatchPage>
{
    private readonly ILocator  _createOccupationJSJS, _updateOccupationJSJS, _deleteOccupationJSJS,
                               /*_confirmDeleteOkJSJS,*/ _updateEducationWithinSubjectYes, _updateEducationWithinSubjectNo,
                               _updateExperienceWithinSubjectYes, _updateExperienceWithinSubjectNo, _createOccupationField,
                               _createEducationWithinSubjectYes, _createEducationWithinSubjectNo, _createExperienceWithinSubjectYes,
                               _createExperienceWithinSubjectNo, _createExperienceTime, _createLatestYearOfWorkExperience, _createSaveOccupationJSJS,
                               _createCancelOccupationJSJS, _updateTermsOfEmploymentOrdinary, _updateWorkingHoursFulltime, _updateWorkingHoursParttime,
                               _updateStartOfEmploymentFast, _updateStartOfEmploymentAgreement, _updateFormOfEmploymentPermanent,
                               _updateFormOfEmploymentTimeLimited, _updateTermsOfEmployment, _updateSaveTermsOfEmployment,
                               _updateCancelTermsOfEmployment, _updateSaveOccupationJSJS, _updateCancelOccupationJSJS,
                               _updateTermsOfEmploymentPensionersAndSeniors;
    
    private static async Task ClickAndWait(Func<Task> fn, int numberOfClicks, int delayInMs = 500)
    {
        for (var i = 0; i < numberOfClicks; i++)
        {
            await fn();
            await Task.Delay(delayInMs);
        }
    }

    public DitJobmatchPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Jeg søger job som
        _createOccupationJSJS = Arguments.Page.GetByTestId("btn-tilfoej-jsjs");
        _updateOccupationJSJS = Arguments.Page.GetByTestId("btn-rediger-jsjs"); 
        _deleteOccupationJSJS = Arguments.Page.GetByTestId("btn-slet-jsjs"); 
        // skal slet funktionaliteten ikke laves som på CV'et? _confirmDeleteYesJSJS = Arguments.Page.GetByTestId("btn-");
        //rediger-modal
        _updateEducationWithinSubjectYes = Arguments.Page.GetByTestId("link-uddannelse-ja-jsjs-redigermodal");//todo i jobnet
        _updateEducationWithinSubjectNo = Arguments.Page.GetByTestId("link-uddannelse-nej-jsjs-redigermodal");//todo i jobnet
        _updateExperienceWithinSubjectYes = Arguments.Page.GetByTestId("link-erfaring-ja-jsjs-redigermodal");//todo i jobnet
        _updateExperienceWithinSubjectNo = Arguments.Page.GetByTestId("link-erfaring-nej-jsjs-redigermodal");//todo i jobnet
        _updateSaveOccupationJSJS = Arguments.Page.GetByTestId("btn-gem-jsjs-redigermodal"); 
        _updateCancelOccupationJSJS = Arguments.Page.GetByTestId("btn-fortryd-jsjs-redigermodal"); 
        //tilføj-model
        _createOccupationField = Arguments.Page.GetByTestId("input-stillingsbetegnelse-jsjs-tilfoejmodal"); 
        _createEducationWithinSubjectYes = Arguments.Page.GetByTestId("input-uddannelse-ja-jsjs-tilfoejmodal"); //todo i jobnet
        _createEducationWithinSubjectNo = Arguments.Page.GetByTestId("input-uddannelse-nej-jsjs-tilfoejmodal");//todo i jobnet
        _createExperienceWithinSubjectYes = Arguments.Page.GetByTestId("link-erfaring-ja-jsjs-tilfoejmodal");//todo i jobnet
        _createExperienceWithinSubjectNo = Arguments.Page.GetByTestId("link-erfaring-nej-jsjs-tilfoejmodal");//todo i jobnet
        _createExperienceTime = Arguments.Page.GetByTestId("input-arbejdserfaring-tid-jsjs-tilfoejmodal");//todo i jobnet
        _createLatestYearOfWorkExperience = Arguments.Page.GetByTestId("input-senest-arbejdserfaring-tid-jsjs-tilfoejmodal");//todo i jobnet
        _createSaveOccupationJSJS = Arguments.Page.GetByTestId("btn-gem-jsjs-tilfoejmodal"); 
        _createCancelOccupationJSJS = Arguments.Page.GetByTestId("btn-fortryd-jsjs-tilfoejmodal"); 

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
    public async Task JegSoegerJobSom(string Stillingsbetegnelse, string Dato)
    {
        await TilfoejJSJS(Stillingsbetegnelse,Dato);
        await Task.Delay(2000);
        await RedigerJSJS();
        await Task.Delay(2000);
        await SletJSJS();
       
    }
        private async Task TilfoejJSJS(string Stillingsbetegnelse, string Dato)
        {
            await _createOccupationJSJS.ClickAsync();
            await _createOccupationField.FillAsync(Stillingsbetegnelse);
            await _createEducationWithinSubjectYes.ClickAsync();
            await _createExperienceWithinSubjectYes.ClickAsync();
            await _createLatestYearOfWorkExperience.FillAsync(Dato);
            await _createSaveOccupationJSJS.ClickAsync();
        }
        private async Task RedigerJSJS()
        {
            await _updateOccupationJSJS.ClickAsync();
            await _updateEducationWithinSubjectNo.ClickAsync();
            await _updateExperienceWithinSubjectNo.ClickAsync();
            await _updateSaveOccupationJSJS.ClickAsync();
        }

        private async Task SletJSJS()
        {
        await _deleteOccupationJSJS.ClickAsync();
        await ClickAndWait(
            () => _deleteOccupationJSJS.ClickAsync(),
            2
            );

        }
    public async Task Ansaettelsesbetingelser()
    {
        await UdfyldAnsaettelsesbetingelser();
        await Task.Delay(2000);
        await RedigerAnsaettelsesbetingelser();
        await Task.Delay(2000);
    }
        private async Task UdfyldAnsaettelsesbetingelser()
        {
            await _updateTermsOfEmployment.ClickAsync();
            await _updateWorkingHoursFulltime.ClickAsync();
            await _updateStartOfEmploymentFast.ClickAsync();
            await _updateFormOfEmploymentPermanent.ClickAsync();
            await _updateTermsOfEmploymentOrdinary.ClickAsync();
            await _updateSaveTermsOfEmployment.ClickAsync();
        }
        private async Task RedigerAnsaettelsesbetingelser()
        {
            await _updateTermsOfEmployment.ClickAsync();
            await _updateWorkingHoursParttime.ClickAsync();
            await _updateStartOfEmploymentAgreement.ClickAsync();
            await _updateFormOfEmploymentTimeLimited.ClickAsync();
            await _updateTermsOfEmploymentPensionersAndSeniors.ClickAsync();
            await _updateSaveTermsOfEmployment.ClickAsync();
        }
}