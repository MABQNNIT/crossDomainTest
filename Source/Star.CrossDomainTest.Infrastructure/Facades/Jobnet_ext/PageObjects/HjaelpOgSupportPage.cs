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
        _addressInput, _postalCodeInput, _cityInput, _phoneNumberInput, _municipalityInput, _chooseFilesButton,
        _cVRKnownButton, _cVRNumberInput, _firstAndLastNameInput, _companyPhoneNUmberInput, _companySubjectInput,
        _companyQuestionInput;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded,
       _waitCallResponseCitizenIncident200BFF, _waitCallResponseCompanyIncident200BFF,
        _waitLoadStateLoad;
    public HjaelpOgSupportPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //sidemenu
        _helpWithSelfServiceSideMenu = Arguments.Page.GetByTestId("sidenav-Hjælp til digital selvbetjening");
        _supportForCitizens = Arguments.Page.GetByTestId("sidenav-Support for borgere");
        _supportForCompanies = Arguments.Page.GetByTestId("sidenav-Support for virksomheder");

        //felter borger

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


        //felter firmaer
        _cVRKnownButton = Arguments.Page.Locator("input[type='radio'][name='cvrKnown'][value='yes']");
        _cVRNumberInput = Arguments.Page.Locator("input[type='text'][name='cvr']");
        _firstAndLastNameInput = Arguments.Page.GetByLabel("Dit for- og efternavn*");
        _companyPhoneNUmberInput = Arguments.Page.GetByLabel("Telefonnummer*"); 
        _companySubjectInput = Arguments.Page.GetByLabel("Emne*");
        _companyQuestionInput = Arguments.Page.GetByTestId("testId-TextArea");

        //waits
        _waitLoadStateLoad = Arguments.Page.WaitForLoadStateAsync(LoadState.Load);
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseCitizenIncident200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/TopDesk/CitizenIncident") && response.Status == 204);
        _waitCallResponseCompanyIncident200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/TopDesk/CompanyIncident") && response.Status == 204);

    }

    public Task OpretSupportSagForBorger()
    {
        return Execute(async arguments =>
        {
            //navigation til siden
            await _supportForCitizens.ClickAsync();
            await _waitNetworkIdle;

            //input til supportsag
            await _mailAddressInput.ClickAsync();
            await _mailAddressInput.FillAsync("startest@test.dk");
            await _subjectInput.ClickAsync();
            await _subjectInput.FillAsync("Test");
            await _questionInput.ClickAsync();
            await _questionInput.FillAsync("Test");
            await _firstNameInput.ClickAsync();
            await _firstNameInput.FillAsync("Test");
            await _lastNameInput.ClickAsync();
            await _lastNameInput.FillAsync("Testersen");
            await _dateOfBirthPicker.ClickAsync();
            await _dateOfBirthPicker.FillAsync("25-10-1995");
            await _dateOfBirthPicker.PressAsync("Enter");
            await _addressInput.ClickAsync();
            await _addressInput.FillAsync("Testergade 4");
            await _postalCodeInput.ClickAsync();
            await _postalCodeInput.FillAsync("2200");
            await _cityInput.ClickAsync();
            await _cityInput.FillAsync("nørrebro");
            await _municipalityInput.ClickAsync();
            await _municipalityInput.FillAsync("København");

            var testDirectory = TestContext.CurrentContext.TestDirectory;
            var acceptedUploadsFolder = Path.Combine(testDirectory, "UploadFiles", "Accepted"); // Change folder name as needed
            var illegalUploadsFolder = Path.Combine(testDirectory, "UploadFiles", "Illegal"); // Change folder name as needed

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

    public Task OpretSupportSagForFirma()
    {
        return Execute(async arguments =>
        {
            //navigation til siden
            await _supportForCompanies.ClickAsync();
            await _waitNetworkIdle;

            //input til supportsag
            await _cVRKnownButton.ClickAsync();
            await _cVRNumberInput.ClickAsync();
            await _cVRNumberInput.FillAsync("12345678");
            await _firstAndLastNameInput.ClickAsync();
            await _firstAndLastNameInput.FillAsync("Test Testersen");
            await _companyPhoneNUmberInput.ClickAsync();
            await _companyPhoneNUmberInput.FillAsync("12345678");
            await _mailAddressInput.ClickAsync();
            await _mailAddressInput.FillAsync("startest@test.dk");
            await _companySubjectInput.ClickAsync();
            await _companySubjectInput.FillAsync("Test");
            await _companyQuestionInput.ClickAsync();
            await _companyQuestionInput.FillAsync("Test");            

            var testDirectory = TestContext.CurrentContext.TestDirectory;
            var acceptedUploadsFolder = Path.Combine(testDirectory, "UploadFiles", "Accepted"); // Change folder name as needed
            var illegalUploadsFolder = Path.Combine(testDirectory, "UploadFiles", "Illegal"); // Change folder name as needed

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
            await _waitCallResponseCompanyIncident200BFF;
            

        });
    }


}
