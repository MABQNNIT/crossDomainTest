using Microsoft.Playwright;
using FluentAssertions;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.AdvanvedSearchBuilder;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class TilmeldOgAfmeldPage : JobnetPageObjectWithMenuBase<TilmeldOgAfmeldPage>
{
    private readonly ILocator _enrollmentStatus, _enrollmentCard, _enrollAndDisenrollButton, _enrollmentModal,
        _jsJsHasEducation, _jsJsHasWorkExperience, _jsJsWorkExperienceYears, _jsJsWorkExperienceMonths, _jsJsLastYearWorked
        , _modalCloseButton, _toastCloseButton;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, 
        _waitCallResponseOccupationSearch200BFF, _waitCallResponseGetPostalDistricy200BFF,
        _waitLoadStateLoad;

    public TilmeldOgAfmeldPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //tilmeldingside og modal
        _enrollmentStatus = Arguments.Page.Locator("[data-testid='enrollment-availability-list.Din status.value']"); //TODO: sæt id i jobnet kode
        _enrollmentCard = Arguments.Page.Locator(".card-content");
        _enrollAndDisenrollButton = _enrollmentCard.GetByRole(AriaRole.Button);
        _enrollmentModal = Arguments.Page.Locator("[class='modal-body']");

        //Jobmatch elementer
        _jsJsHasEducation = Arguments.Page.GetByTestId("input-EnrollmentJsJsStep_hasEducation");
        _jsJsHasWorkExperience = Arguments.Page.GetByTestId("input-EnrollmentJsJsStep_hasWorkExperience");
        _jsJsWorkExperienceYears = Arguments.Page.GetByTestId("input-EnrollmentJsJsStep_workExperienceYears");
        _jsJsWorkExperienceMonths = Arguments.Page.GetByTestId("input-EnrollmentJsJsStep_workExperienceMonths");
        _jsJsLastYearWorked =  Arguments.Page.GetByTestId("input-EnrollmentJsJsStep_lastYearWorked");

        //Modal luk
        _modalCloseButton = Arguments.Page.Locator("button:has([aria-hidden='false'])"); ;

        //Toast luk
        _toastCloseButton = Arguments.Page.Locator("button[class='toast-close']");

        //waits
        _waitLoadStateLoad = Arguments.Page.WaitForLoadStateAsync(LoadState.Load);
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseOccupationSearch200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/OccupationSearch?") && response.Status == 200);
        _waitCallResponseGetPostalDistricy200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/EksterneData/GetPostalDistricts?") && response.Status == 200);
    }

    public Task TilmeldTestBorger(SearchOptions testCase, TestUser testUser)
    {
        return Execute(async arguments =>
        {
            List<string> enrollmentErrors = new List<string>();

            await Expect(_enrollmentStatus).ToBeVisibleAsync();
            var enrollmentStatusText = _enrollmentStatus.InnerTextAsync().ToString();
            enrollmentStatusText.Should().NotBeNull();
            enrollmentStatusText.Should().NotBeEmpty();

            await Expect(_enrollAndDisenrollButton).ToBeVisibleAsync();
            await _enrollAndDisenrollButton.ClickAsync();

            if (testCase.EnrollmentValue == "0" && testCase.InsuredValue == "1")
            {
                await _enrollmentModal.Locator("input[type='radio'][value='dagpenge']").ClickAsync();
            }

            if (testCase.EnrollmentValue == "0" && testCase.InsuredValue == "0")
            {
                await _enrollmentModal.Locator("input[type='radio'][value='kontanthjaelpOgAndreYdelser']").ClickAsync();
            }

            if (testCase.EnrollmentValue == "0" && testCase.InsuredValue == "1")
            {
                await _enrollmentModal.Locator("input[type='radio'][value='ledigUdenYdelse']").ClickAsync();
                Expect(_enrollmentModal.Locator("input[type='radio'][value='dimittend']")).ToBeVisibleAsync();
                Expect(_enrollmentModal.Locator("input[type='radio'][value='andreAarsager']")).ToBeVisibleAsync();
                await _enrollmentModal.Locator("input[type='radio'][value='dimittend']").ClickAsync();

            }
            //await _enrollmentModal.Locator("input[type='radio'][value='dagpenge']").ClickAsync();
            await _enrollmentModal.GetByRole(AriaRole.Button, new() { Name = "Gem og fortsæt" }).ClickAsync();
            var headerLocator = _enrollmentModal.Locator("h1.mt-6:has-text('Hvilke job søger du?')");
            if (await headerLocator.IsVisibleAsync())
            {
                await _enrollmentModal.GetByTestId("btn-toggle-search-mode").ClickAsync();

                var inputLocator = _enrollmentModal.Locator("[role='combobox']");

                await inputLocator.FillAsync("Personalekonsulent");
                await _waitCallResponseOccupationSearch200BFF;
                await Arguments.Page.WaitForSelectorAsync("[role='option']", new() { State = WaitForSelectorState.Attached });
                await Arguments.Page.Keyboard.PressAsync("Enter");    
                
                /*Arguments.Page.Locator("[role='option']").Filter(new LocatorFilterOptions
                {
                    HasText = "Personalekonsulent" // Replace with the text you're looking for
                }).PressAsync("Tab");*/
                await _waitDOMContentLoaded;

                await Arguments.Page.WaitForSelectorAsync("[data-testid='input-EnrollmentJsJsStep_hasEducation']", new() { State = WaitForSelectorState.Attached });
                await _jsJsHasEducation.IsVisibleAsync();

                _jsJsHasEducation.Locator("input[name='_hasEducation'][value='yes']").CheckAsync();
                Expect(_jsJsHasEducation.Locator("input[name='_hasEducation'][value='yes']")).ToBeCheckedAsync();
                _jsJsHasWorkExperience.Locator("input[name ='_hasWorkExperience'][value='yes']").CheckAsync();
                await _waitDOMContentLoaded;

                await _jsJsWorkExperienceYears.FillAsync("10");
                await _jsJsWorkExperienceMonths.FillAsync("10");
                await _waitLoadStateLoad;
                await _jsJsLastYearWorked.FillAsync("2001");
                await _waitLoadStateLoad;
                //await _jsJsLastYearWorked.PressAsync("Enter");

                await _enrollmentModal.GetByTestId("btn-EnrollmentJsJsStep_addPosition").ClickAsync();

                //await _enrollmentModal.GetByRole(AriaRole.Button, new() { Name = "Tilføj stilling" }).ClickAsync();

                await _enrollmentModal.GetByRole(AriaRole.Button, new() { Name = "Gem og fortsæt" }).ClickAsync();
                await _waitLoadStateLoad;

                var jobmatchElements2 = this.Arguments.Page.GetByTestId("jsjs-entries-0.Stillingsbetegnelse:.value");
                Expect(jobmatchElements2).ToHaveTextAsync("Personalekonsulent");


                await _enrollmentModal.GetByRole(AriaRole.Button, new() { Name = "Meld dig ledig" }).ClickAsync();
                await _waitLoadStateLoad;
            }
            
            var jobmatchElements3 = this.Arguments.Page.Locator("ul");
            if (testCase.InsuredValue == "1")
            {
                string enrollmentTypeRecieptText = "Jeg søger om dagpenge";
                if (Expect(jobmatchElements3).ToHaveTextAsync(enrollmentTypeRecieptText).Equals(false))
                {
                    enrollmentErrors.Add($"The user {testUser.Username} was not shown the correct information about enrollment type. Did not contain {enrollmentTypeRecieptText}");
                }

            }
            if (testCase.InsuredValue == "0" && testCase.ContactGroupIndex == "2")
            {


                string enrollmentTypeRecieptText = "Jeg søger om kontanthjælp";
                if (Expect(jobmatchElements3).ToHaveTextAsync(enrollmentTypeRecieptText).Equals(false))
                {
                    enrollmentErrors.Add($"The user {testUser.Username} was not shown the correct information about enrollment type. Did not contain {enrollmentTypeRecieptText}");
                }
            }



            if (Expect(Arguments.Page.GetByRole(AriaRole.Alert).Locator("p")).ToHaveTextAsync("Vi har modtaget dine oplysninger").Equals(false)
             && Expect(Arguments.Page.GetByRole(AriaRole.Heading, new()
             {
                 Name = "Du er nu tilmeldt"
             })).Equals(false))
            {
                enrollmentErrors.Add($"The user {testUser.Username} was not able to enroll as a dagpengemodtager");
                //closeButtons = await Arguments.Page.Locator("button.modal-close.function-link").AllAsync();
                await _modalCloseButton.ClickAsync();
                await _waitLoadStateLoad;               
                await this.Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Ja, luk formular" }).ClickAsync();
                await Arguments.Page.GetByTestId("btn-logud").ClickAsync();
                await Arguments.Page.GetByTestId("btn-bekraeft-logud").ClickAsync();
                await _waitLoadStateLoad;

            }
            //closeButtons = await Arguments.Page.Locator("button.modal-close.function-link").AllAsync();
            await _modalCloseButton.ClickAsync();
            await _waitLoadStateLoad;            
            await this.Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Ja, luk formular" }).ClickAsync();
            await Arguments.Page.GetByTestId("btn-logud").ClickAsync();
            await Arguments.Page.GetByTestId("btn-bekraeft-logud").ClickAsync();
            await _waitLoadStateLoad;
            
            enrollmentErrors.Count.Should().Be(0, $"because errors were found:\n{string.Join("\n", enrollmentErrors)}");
        });

    }
}

