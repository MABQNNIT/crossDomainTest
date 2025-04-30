using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects.AdvanvedSearchBuilder;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class AdvancedPersonSearchPage : LssPageObjectBase<AdvancedPersonSearchPage>
{
    public AdvancedPersonSearchPage(UiTestArguments args) : base(args)
    {
    }

    public async Task<string> GetRandom8DigitNumberAsync(SearchOptions options)
    {
        var helpPage = Arguments.Page;
    RETRY_LOOP:
        bool addressIsUnknown = true;
        while (addressIsUnknown)
        {
            // Set number of rows
            await helpPage.Locator("#noOfRows").FillAsync(options.Rows);

            await SelectDropdownIfProvided(options.JobCenterIndex, "jobcenter");
            await SelectDropdownIfProvided(options.UnemploymentFundIndex, "akasse");
            await SelectDropdownIfProvided(options.PersonCategoryIndex, "personCategory");
            await SelectDropdownIfProvided(options.ClientCategoryIndex, "clientCategory");
            await SelectDropdownIfProvided(options.ContactGroupIndex, "contactGroup");
            await SelectDropdownIfProvided(options.Absence, "absenceType");

            await CheckCheckboxIfProvided(options.EnrollmentValue, "enrollment");
            await CheckCheckboxIfProvided(options.InsuredValue, "insured");
            await CheckCheckboxIfProvided(options.HasJobnetAccount, "hasCv");
            await CheckCheckboxIfProvided(options.HasIntegrationContract, "hasIntegrationContract");
            await CheckCheckboxIfProvided(options.HasUnemploymentCounters, "hasBenefitsGrading");
            await CheckCheckboxIfProvided(options.HasNotAbsence, "hasNotAbsence");

            // Birthdate range
            if (!string.IsNullOrEmpty(options.BirthdateFrom))
            {
                await helpPage.Locator("#ageFrom").FillAsync(options.BirthdateFrom);
            }
            if (!string.IsNullOrEmpty(options.BirthdateTo))
            {
                await helpPage.Locator("#ageTo").FillAsync(options.BirthdateTo);
            }

            await helpPage.WaitForLoadStateAsync(LoadState.Load);

            // Submit search
            await helpPage.GetByRole(AriaRole.Button, new() { Name = "Søg" }).ClickAsync();
            await helpPage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            await helpPage.WaitForSelectorAsync("div.accordion.fixed.simpleAccordionContent", new() { State = WaitForSelectorState.Attached });

            // Extract 8-digit numbers
            var tableCells = await helpPage.Locator("table tr td:first-child").AllAsync();
            var eightDigitNumbers = new List<string>();
            var regex = new Regex(@"\b(0[1-9]|[12][0-9]|3[01])(0[1-9]|1[0-2])\d{2}\d{4}\b");

            foreach (var cell in tableCells)
            {
                var text = await cell.InnerTextAsync();
                foreach (System.Text.RegularExpressions.Match match in regex.Matches(text))
                {
                    eightDigitNumbers.Add(match.Value);
                }
            }

            if (eightDigitNumbers.Count == 0)
                throw new Exception("No valid 8-digit numbers found.");

            var random = new Random();
            var chosenNumber = eightDigitNumbers[random.Next(eightDigitNumbers.Count)];

            var matchingCell = tableCells.FirstOrDefault(cell => (cell.InnerTextAsync().GetAwaiter().GetResult()).Trim() == chosenNumber);

            if (matchingCell != null)
            {
                await matchingCell.Locator("a").ClickAsync();
            }
            else
            {
                Console.WriteLine("Matching cell not found.");
            }

            var addressLocator = helpPage.Locator("table.detailView tr td:has-text('Adresse')").First;
            var addressText = (await addressLocator.InnerTextAsync()).Replace("\u00A0", " ").Trim();

            if (addressText.Contains("Ukendt vejnavn"))
            {
                addressIsUnknown = true;
                await helpPage.CloseAsync();
                goto RETRY_LOOP;
            }

            await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/");
            addressIsUnknown = false;
            return chosenNumber;
        }

        throw new Exception("Unexpected exit from retry loop without a result.");
        async Task SelectDropdownIfProvided(string? index, string dropdownId)
        {
            if (!string.IsNullOrEmpty(index))
            {
                var element = helpPage.Locator($"#{dropdownId}_chosen");
                await element.ClickAsync();
                await element.Locator($"li[data-option-array-index='{index}']").ClickAsync();
            }
        }
        async Task CheckCheckboxIfProvided(string? value, string inputName)
        {
            if (!string.IsNullOrEmpty(value))
            {
                await helpPage.Locator($"input[name='{inputName}'][value='{value}']").CheckAsync();
            }
        }
    }

}