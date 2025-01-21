using Microsoft.Playwright;
namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class MoedebookingModal : JobnetPageObjectBase<MoedebookingModal>
{
    private readonly ILocator _saveAndContinueBookingFlow, _meetingPurposeJobInterview, _meetingPurposeJobInterviewFromCV,
                              _meetingPurposeJobInterviewFromJobsearch, _chooseCaseworkerNoPreference, _meetingFormInPerson,
                              _meetingFormPhone, _meetingFormOnline, _meetingDateAccordion,
                              _meetingTime, _acceptDutiesAndRights, _bookMeetingButton,
                              _goToCalendarButton, _closeModal;
    public MoedebookingModal(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //generiske knapper
        _saveAndContinueBookingFlow = Arguments.Page.GetByTestId("");
        _closeModal = Arguments.Page.GetByTestId("");


        //Formål med mødet
        _meetingPurposeJobInterview = Arguments.Page.GetByTestId("");
        _meetingPurposeJobInterviewFromCV = Arguments.Page.GetByTestId("");
        _meetingPurposeJobInterviewFromJobsearch = Arguments.Page.GetByTestId("");

        //Vælg sagsbehandler
        _chooseCaseworkerNoPreference = Arguments.Page.GetByTestId("");

        //Vælg Mødetidspunkt

        /// Vælg Mødeform
        _meetingFormInPerson = Arguments.Page.GetByTestId("");
        _meetingFormPhone = Arguments.Page.GetByTestId("");
        _meetingFormOnline = Arguments.Page.GetByTestId("");

        /// Vælg mødetidspunkt
        _meetingDateAccordion = Arguments.Page.Locator("[data-testid^='btn-moededato-']"); //mangler at blive sat i koden
        _meetingTime = Arguments.Page.Locator("[data-testid^='btn-moedetid-']"); //mangler at blive sat i koden

        // Rettigheder og pligter
        _acceptDutiesAndRights = Arguments.Page.GetByTestId("");

        // Opsummering
        _bookMeetingButton = Arguments.Page.GetByTestId("");

        // Kvittering
        _goToCalendarButton = Arguments.Page.GetByTestId("");
        
    }


    public Task<DineOpgaverPage> GennemfoerMoedebooking()
    {
        return Execute(async arguments =>
        {
            await _meetingPurposeJobInterview.ClickAsync();
            await _saveAndContinueBookingFlow.ClickAsync();
            await _chooseCaseworkerNoPreference.ClickAsync();
            await _saveAndContinueBookingFlow.ClickAsync();
            await _meetingFormInPerson.ClickAsync();
            var firstElementMeetingDateAccordion = _meetingDateAccordion.First;
            await firstElementMeetingDateAccordion.ClickAsync();
            var firstElementMeetingTime = _meetingTime.First;
            await firstElementMeetingTime.ClickAsync();
            await _saveAndContinueBookingFlow.ClickAsync();
            await _acceptDutiesAndRights.ClickAsync();
            await _saveAndContinueBookingFlow.ClickAsync();
            await _bookMeetingButton.ClickAsync();
            await _closeModal.ClickAsync();
            return new DineOpgaverPage(Arguments);

        });
    }

    
}