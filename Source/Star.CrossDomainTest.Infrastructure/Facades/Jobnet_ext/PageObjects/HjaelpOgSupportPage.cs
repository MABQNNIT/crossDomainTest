using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Playwright;
using static System.Net.Mime.MediaTypeNames;
using System.Net.NetworkInformation;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.Infrastructure.UiTest;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class HjaelpOgSupportPage : JobnetPageObjectWithMenuBase<HjaelpOgSupportPage>
{
    private readonly ILocator _helpWithSelfServiceSideMenu, _supportForCitizens, _supportForCompanies, 
        _mailAddressInput, _subjectInput, _questionInput, _firstNameInput, _lastNameInput, _dateOfBirthPicker,
        _addressInput, _postalCodeInput, _cityInput, _phoneNumberInput, _municipalityInput, _chooseFilesButton;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded,
       _waitCallResponseCitizenIncident200BFF,_waitLoadStateLoad;
    public HjaelpOgSupportPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //sidemenu
        _helpWithSelfServiceSideMenu = Arguments.Page.GetByTestId("sidenav-Hjælp til digital selvbetjening");
        _supportForCitizens = Arguments.Page.GetByTestId("sidenav-Support for borgere");
        _supportForCompanies = Arguments.Page.GetByTestId("sidenav-Support for virksomheder");

        //felter på support siden

        _mailAddressInput = Arguments.Page.GetByLabel("Mail-adresse*");
        _subjectInput = Arguments.Page.GetByLabel("EmneLukVær opmærksom på, at");
        _questionInput = Arguments.Page.GetByTestId("testId-TextArea");
        _firstNameInput = Arguments.Page.GetByLabel("Fornavn*");
        _lastNameInput = Arguments.Page.GetByLabel("Efternavn*");
        _dateOfBirthPicker = Arguments.Page.GetByPlaceholder("F.eks. 25-07-");
        _addressInput = Arguments.Page.GetByLabel("Adresse*", new() { Exact = true });
        _postalCodeInput = Arguments.Page.GetByLabel("Postnummer*");
        _cityInput = Arguments.Page.GetByLabel("By*");
        _phoneNumberInput = Arguments.Page.GetByLabel("Telefonnummer*");
        _municipalityInput = Arguments.Page.GetByLabel("Kommune*");
        _chooseFilesButton = Arguments.Page.GetByTestId("btn-vedhæft-fil");



        //waits
        _waitLoadStateLoad = Arguments.Page.WaitForLoadStateAsync(LoadState.Load);
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseCitizenIncident200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/TopDesk/CitizenIncident") && response.Status == 204);
    } 

    public Task OpretSupportSagForBorger()
    {
        return Execute(async arguments =>        {

            await _mailAddressInput.GetByLabel("Mail-adresse*").ClickAsync();
            await _mailAddressInput.GetByLabel("Mail-adresse*").FillAsync("startest@test.dk");
            await _subjectInput.GetByLabel("EmneLukVær opmærksom på, at").ClickAsync();
            await _subjectInput.GetByLabel("EmneLukVær opmærksom på, at").FillAsync("Test");
            await _questionInput.GetByTestId("testId-TextArea").ClickAsync();
            await _questionInput.GetByTestId("testId-TextArea").FillAsync("Test");
            await _firstNameInput.GetByLabel("Fornavn*").ClickAsync();
            await _firstNameInput.GetByLabel("Fornavn*").FillAsync("Test");
            await _lastNameInput.GetByLabel("Efternavn*").ClickAsync();
            await _lastNameInput.GetByLabel("Efternavn*").FillAsync("Testersen");
            await _dateOfBirthPicker.GetByPlaceholder("F.eks. 25-07-").ClickAsync();
            await _dateOfBirthPicker.GetByPlaceholder("F.eks. 25-07-").FillAsync("25-10-1995");
            await _dateOfBirthPicker.GetByPlaceholder("F.eks. 25-07-").PressAsync("Enter");
            await _addressInput.GetByLabel("Adresse*", new() { Exact = true }).ClickAsync();
            await _addressInput.GetByLabel("Adresse*", new() { Exact = true }).FillAsync("Testergade 4");
            await _postalCodeInput.GetByLabel("Postnummer*").ClickAsync();
            await _postalCodeInput.GetByLabel("Postnummer*").FillAsync("2200");
            await _cityInput.GetByLabel("By*").ClickAsync();
            await _cityInput.GetByLabel("By*").FillAsync("nørrebro");
            await _municipalityInput.GetByLabel("Kommune*").ClickAsync();
            await _municipalityInput.GetByLabel("Kommune*").FillAsync("København");

            var testDirectory = TestContext.CurrentContext.TestDirectory;
            var acceptedUploadsFolder = Path.Combine(testDirectory, "AcceptedUploadFiles"); // Change folder name as needed
            var illegalUploadsFolder = Path.Combine(testDirectory, "IllegalUploadFiles"); // Change folder name as needed

            // Get all files in the folder
            var filePaths = Directory.GetFiles(acceptedUploadsFolder);
            var fileNames = filePaths.Select(Path.GetFileName); // Extract only file names

            var fileChooser = await Arguments.Page.RunAndWaitForFileChooserAsync(async () =>
            {
                await Arguments.Page.GetByText("Vælg filer").ClickAsync();
            });

            // Upload multiple files
            await fileChooser.SetFilesAsync(filePaths);

            // Validate that each file is visible and present in the form
            foreach (var fileName in fileNames)
            {
                await Expect(Arguments.Page.GetByText(fileName)).ToBeVisibleAsync();
                await Expect(Arguments.Page.Locator("form")).ToContainTextAsync(fileName);
            }

            //Illegal file types
            filePaths = Directory.GetFiles(illegalUploadsFolder);
            fileNames = filePaths.Select(Path.GetFileName); // Extract only file names

            fileChooser = await Arguments.Page.RunAndWaitForFileChooserAsync(async () =>
            {
                await Arguments.Page.GetByText("Vælg filer").ClickAsync();
            });

            // Try and fail to upload multiple files
            await fileChooser.SetFilesAsync(filePaths);

            // Validate that each file is visible and present in the form
            foreach (var fileName in fileNames)
            {
                await Expect(Arguments.Page.GetByText(fileName)).Not.ToBeVisibleAsync();
                await Expect(Arguments.Page.Locator("form")).Not.ToContainTextAsync(fileName);
            }

            await Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Send" }).ClickAsync();
            await _waitCallResponseCitizenIncident200BFF;
        });
    }

    
}
