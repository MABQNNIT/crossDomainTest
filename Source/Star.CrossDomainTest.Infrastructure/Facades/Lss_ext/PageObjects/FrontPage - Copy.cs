using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

using System.Text.RegularExpressions;
using Microsoft.Playwright;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
public record SearchOptions
{
    internal SearchOptions()
    {
        
    }
    public string? JobCenterIndex { get; init; }
    public string? UnemploymentFundIndex { get; init; }
    public string? PersonCategoryIndex { get; init; }
    public string? ClientCategoryIndex { get; init; }
    public string? ContactGroupIndex { get; init; }
    public string? EnrollmentValue { get; init; }
    public string? InsuredValue { get; init; }
    public string? HasJobnetAccount { get; init; }
    public string? HasIntegrationContract { get; init; }
    public string? HasUnemploymentCounters { get; init; }
    public string? HasNotAbsence { get; init; }
    public string? Absence { get; init; }
    public string? BirthdateFrom { get; init; }
    public string? BirthdateTo { get; init; }
    public string Rows { get; init; } = "100";
}

public class SearchOptionsBuilder
{
    private SearchOptions _options = new();

    public SearchOptionsBuilder AsDagpengeModtager()
    {
        _options = _options with { ContactGroupIndex = "2" };
        return this;
    }

    public SearchOptionsBuilder AsKontanthjaelpsmodtager()
    {
        _options = _options with { ContactGroupIndex = "2" };
        return this;
    }

    public SearchOptionsBuilder WithJobCenterIndex(string jobCenterIndex)
    {
        _options = _options with { JobCenterIndex = jobCenterIndex };
        return this;
    }

    public SearchOptionsBuilder WithUnemploymentFundIndex(string unemploymentFundIndex)
    {
        _options = _options with { UnemploymentFundIndex = unemploymentFundIndex };
        return this;
    }

    public SearchOptionsBuilder WithPersonCategoryIndex(string personCategoryIndex)
    {
        _options = _options with { PersonCategoryIndex = personCategoryIndex };
        return this;
    }

    public SearchOptionsBuilder WithClientCategoryIndex(string clientCategoryIndex)
    {
        _options = _options with { ClientCategoryIndex = clientCategoryIndex };
        return this;
    }

    public SearchOptionsBuilder WithContactGroupIndex(string contactGroupIndex)
    {
        _options = _options with { ContactGroupIndex = contactGroupIndex };
        return this;
    }

    public SearchOptionsBuilder WithEnrollmentValue(string enrollmentValue)
    {
        _options = _options with { EnrollmentValue = enrollmentValue };
        return this;
    }

    public SearchOptionsBuilder WithInsuredValue(string insuredValue)
    {
        _options = _options with { InsuredValue = insuredValue };
        return this;
    }

    public SearchOptionsBuilder WithHasJobnetAccount(string hasJobnetAccount)
    {
        _options = _options with { HasJobnetAccount = hasJobnetAccount };
        return this;
    }

    public SearchOptionsBuilder WithHasIntegrationContract(string hasIntegrationContract)
    {
        _options = _options with { HasIntegrationContract = hasIntegrationContract };
        return this;
    }

    public SearchOptionsBuilder WithHasUnemploymentCounters(string hasUnemploymentCounters)
    {
        _options = _options with { HasUnemploymentCounters = hasUnemploymentCounters };
        return this;
    }

    public SearchOptionsBuilder WithHasNotAbsence(string hasNotAbsence)
    {
        _options = _options with { HasNotAbsence = hasNotAbsence };
        return this;
    }

    public SearchOptionsBuilder WithAbsence(string absence)
    {
        _options = _options with { Absence = absence };
        return this;
    }

    public SearchOptionsBuilder WithBirthdateFrom(string birthdateFrom)
    {
        _options = _options with { BirthdateFrom = birthdateFrom };
        return this;
    }

    public SearchOptionsBuilder WithBirthdateTo(string birthdateTo)
    {
        _options = _options with { BirthdateTo = birthdateTo };
        return this;
    }

    public SearchOptionsBuilder WithRows(string rows)
    {
        _options = _options with { Rows = rows };
        return this;
    }

    public SearchOptions Build()
    {
        return _options;
    }
}


public class AdvancedPersonSearchPage : LssPageObjectBase<AdvancedPersonSearchPage>
{
    // Locators
    private readonly ILocator _searchCellLink;
    private readonly ILocator _personAdvancedSearchLink;
    private readonly ILocator _noOfRowsInput;
    private readonly ILocator _jobCenterDropdown;
    private readonly ILocator _unemploymentFundDropdown;
    private readonly ILocator _personCategoryDropdown;
    private readonly ILocator _clientCategoryDropdown;
    private readonly ILocator _contactGroupDropdown;
    private readonly ILocator _absenceDropdown;
    private readonly ILocator _birthdateFromInput;
    private readonly ILocator _birthdateToInput;
    private readonly ILocator _searchButton;
    private readonly ILocator _accordionContent;
    private readonly ILocator _firstColumnCells;
    private readonly ILocator _addressField;

    public AdvancedPersonSearchPage(UiTestArguments args) : base(args)
    {
        var page = args.Page;
        _searchCellLink = page.GetByRole(AriaRole.Cell, new() { Name = "Søgning", Exact = true }).Locator("a");
        _personAdvancedSearchLink = page.GetByRole(AriaRole.Link, new() { Name = "Personer (udvidet søgning)" });
        _noOfRowsInput = page.Locator("#noOfRows");
        _jobCenterDropdown = page.Locator("#jobcenter_chosen");
        _unemploymentFundDropdown = page.Locator("#akasse_chosen");
        _personCategoryDropdown = page.Locator("#personCategory_chosen");
        _clientCategoryDropdown = page.Locator("#clientCategory_chosen");
        _contactGroupDropdown = page.Locator("#contactGroup_chosen");
        _absenceDropdown = page.Locator("#absenceType_chosen");
        _birthdateFromInput = page.Locator("#ageFrom");
        _birthdateToInput = page.Locator("#ageTo");
        _searchButton = page.GetByRole(AriaRole.Button, new() { Name = "Søg" });
        _accordionContent = page.Locator("div.accordion.fixed.simpleAccordionContent");
        _firstColumnCells = page.Locator("table tr td:first-child");
        _addressField = page.Locator("table.detailView tr td:has-text('Adresse')").First;
    }

    public async Task<string> Search(SearchOptions options)
    {
    //RETRY_LOOP:
    //    bool addressIsUnknown = true;
    //    while (addressIsUnknown)
    //    {
    //        // Set number of rows
    //        await helpPage.Locator("#noOfRows").FillAsync(options.Rows);

    //        // Handle dropdowns
    //        async Task SelectDropdownIfProvided(string? index, string dropdownId)
    //        {
    //            if (!string.IsNullOrEmpty(index))
    //            {
    //                var element = helpPage.Locator($"#{dropdownId}_chosen");
    //                await element.ClickAsync();
    //                await element.Locator($"li[data-option-array-index='{index}']").ClickAsync();
    //            }
    //        }

    //        await SelectDropdownIfProvided(options.JobCenterIndex, "jobcenter");
    //        await SelectDropdownIfProvided(options.UnemploymentFundIndex, "akasse");
    //        await SelectDropdownIfProvided(options.PersonCategoryIndex, "personCategory");
    //        await SelectDropdownIfProvided(options.ClientCategoryIndex, "clientCategory");
    //        await SelectDropdownIfProvided(options.ContactGroupIndex, "contactGroup");
    //        await SelectDropdownIfProvided(options.Absence, "absenceType");

    //        // Handle checkboxes
    //        async Task CheckCheckboxIfProvided(string? value, string inputName)
    //        {
    //            if (!string.IsNullOrEmpty(value))
    //            {
    //                await helpPage.Locator($"input[name='{inputName}'][value='{value}']").CheckAsync();
    //            }
    //        }

    //        await CheckCheckboxIfProvided(options.EnrollmentValue, "enrollment");
    //        await CheckCheckboxIfProvided(options.InsuredValue, "insured");
    //        await CheckCheckboxIfProvided(options.HasJobnetAccount, "hasCv");
    //        await CheckCheckboxIfProvided(options.HasIntegrationContract, "hasIntegrationContract");
    //        await CheckCheckboxIfProvided(options.HasUnemploymentCounters, "hasBenefitsGrading");
    //        await CheckCheckboxIfProvided(options.HasNotAbsence, "hasNotAbsence");

    //        // Birthdate range
    //        if (!string.IsNullOrEmpty(options.BirthdateFrom))
    //        {
    //            await helpPage.Locator("#ageFrom").FillAsync(options.BirthdateFrom);
    //        }
    //        if (!string.IsNullOrEmpty(options.BirthdateTo))
    //        {
    //            await helpPage.Locator("#ageTo").FillAsync(options.BirthdateTo);
    //        }

    //        await helpPage.WaitForLoadStateAsync(LoadState.Load);

    //        // Submit search
    //        await helpPage.GetByRole(AriaRole.Button, new() { Name = "Søg" }).ClickAsync();
    //        await helpPage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    //        await helpPage.WaitForSelectorAsync("div.accordion.fixed.simpleAccordionContent", new() { State = WaitForSelectorState.Attached });

    //        // Extract 8-digit numbers
    //        var tableCells = await helpPage.Locator("table tr td:first-child").AllAsync();
    //        var eightDigitNumbers = new List<string>();
    //        var regex = new Regex(@"\b(0[1-9]|[12][0-9]|3[01])(0[1-9]|1[0-2])\d{2}\d{4}\b");

    //        foreach (var cell in tableCells)
    //        {
    //            var text = await cell.InnerTextAsync();
    //            foreach (Match match in regex.Matches(text))
    //            {
    //                eightDigitNumbers.Add(match.Value);
    //            }
    //        }

    //        if (eightDigitNumbers.Count == 0)
    //            throw new Exception("No valid 8-digit numbers found.");

    //        var random = new Random();
    //        var chosenNumber = eightDigitNumbers[random.Next(eightDigitNumbers.Count)];

    //        var matchingCell = tableCells.FirstOrDefault(async cell =>
    //            (await cell.InnerTextAsync()).Trim() == chosenNumber
    //        );

    //        if (matchingCell != null)
    //        {
    //            await matchingCell.Locator("a").ClickAsync();
    //        }
    //        else
    //        {
    //            Console.WriteLine("Matching cell not found.");
    //        }

    //        var addressLocator = helpPage.Locator("table.detailView tr td:has-text('Adresse')").First;
    //        var addressText = (await addressLocator.InnerTextAsync()).Replace("\u00A0", " ").Trim();

    //        if (addressText.Contains("Ukendt vejnavn"))
    //        {
    //            addressIsUnknown = true;
    //            await helpPage.CloseAsync();
    //            goto RETRY_LOOP;
    //        }

    //        await helpPage.GotoAsync("https://mitidsimulator.test-devtest4-nemlog-in.dk/");
    //        addressIsUnknown = false;
    //        return chosenNumber;
    //    }

        throw new Exception("Unexpected exit from retry loop without a result.");
    }

}
