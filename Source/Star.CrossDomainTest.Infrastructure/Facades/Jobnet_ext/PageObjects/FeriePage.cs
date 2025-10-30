using FluentAssertions;
using Microsoft.Playwright;
using NetTopologySuite.Mathematics;
using NUnit.Framework;
using Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.AdvanvedSearchBuilder;
using System.Globalization;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FeriePage : JobnetPageObjectWithMenuBase<FeriePage>
{
    private readonly ILocator  _vacationCard, _showVacationButton, _deleteVacationButton, _modalDeleteVacationButton, _deleteVacationConfirmButton, _registerVacationButton, _vacationDetails, _vacationDatePicker
        , _vacationCardDates, _vacationStartDate, _vacationEndDate, _submitVacation, _cancelSubmit, _modalCloseButton;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, 
        _waitCallResponseOccupationSearch200BFF, _waitCallResponseGetPostalDistricy200BFF,
        _waitCallResponseVacation200BFF, _waitLoadStateLoad;

    public FeriePage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //Ferieoversigt og modal
        
        _vacationCard = Arguments.Page.Locator("[data-testid^='vacation-card']");
        _vacationCardDates = Arguments.Page.GetByTestId("text-vacation-to-from");
        _showVacationButton = Arguments.Page.GetByTestId("btn-vacation-show");
        _deleteVacationButton = Arguments.Page.GetByTestId("btn-vacation-delete");
        _registerVacationButton = Arguments.Page.GetByTestId("btn-register-vacation");
        _submitVacation = Arguments.Page.GetByTestId("btn-submit-vacation");
        _cancelSubmit = Arguments.Page.GetByTestId("cancel-submit");
        _vacationDetails = Arguments.Page.Locator("[class='modal-body']");
        _vacationStartDate = Arguments.Page.GetByTestId("row-text-vacation-start-date");
        _vacationEndDate = Arguments.Page.GetByTestId("row-text-vacation-end-date");
        _vacationDatePicker = Arguments.Page.Locator("#vacation-date-picker");
        _modalDeleteVacationButton = Arguments.Page.Locator("button", new PageLocatorOptions { HasTextString = "Slet ferie" });
        _deleteVacationConfirmButton = Arguments.Page.Locator("button", new PageLocatorOptions { HasTextString = "Ja, jeg vil slette min ferie" });

        //Modal luk
        _modalCloseButton = Arguments.Page.Locator("button:has([aria-hidden='false'])"); ;

        //waits
        _waitLoadStateLoad = Arguments.Page.WaitForLoadStateAsync(LoadState.Load);
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseOccupationSearch200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/OccupationSearch?") && response.Status == 200);
        _waitCallResponseGetPostalDistricy200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/EksterneData/GetPostalDistricts?") && response.Status == 200);
        _waitCallResponseVacation200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/Vacation") && response.Status == 200);
    }

    public Task VisFerieOversigt()
    {
        return Execute(async arguments =>
        {
            var vacationErrors = new List<string>();

            var vacationCards = await _vacationCard.AllAsync();

            int currentVacationCardIndex = 0;
            foreach (var vacationCard in vacationCards)

            {

                var vacationToAndFrom = await vacationCard.Locator("[data-testid='text-vacation-to-from']").InnerTextAsync();

                var pattern = @"Fra:\s*(\d{1,2}\. [a-zæøå]+ \d{4})\s*Til:\s*(\d{1,2}\. [a-zæøå]+ \d{4})";
                var match = Regex.Match(vacationToAndFrom, pattern, RegexOptions.IgnoreCase);

                if (match.Success)
                {
                    var fromDate = match.Groups[1].Value;
                    var toDate = match.Groups[2].Value;
                    Console.WriteLine($"From: {fromDate}, To: {toDate}");
                    currentVacationCardIndex++;
                }
                else
                {
                    vacationErrors.Add($"Missing information on card vacationcard index {currentVacationCardIndex}");
                    Console.WriteLine($"Missing information on card vacationcard index {currentVacationCardIndex}");
                    currentVacationCardIndex++;
                }

            }
            if (vacationErrors.Count != 0)
{
    throw new Exception($"Errors found:\n{string.Join("\n", vacationErrors)}");
}

            
        });

    }
    public Task VisFeriedetaljer()
    {
        return Execute(async arguments =>
        {
            var vacationErrors = new List<string>();

            var vacationCards = await _vacationCard.AllAsync();

            int currentVacationCardIndex = 0;
            foreach (var vacationCard in vacationCards)

            {

                await _vacationDetails.IsVisibleAsync();
                await _showVacationButton.ClickAsync();
                var vacationStartDate = await vacationCard.GetByTestId("row-text-vacation-start-date").InnerTextAsync();
                var vacationEndDate = await vacationCard.GetByTestId("row-text-vacation-end-date").InnerTextAsync();

                if (!string.IsNullOrEmpty(vacationStartDate) && !string.IsNullOrEmpty(vacationEndDate))
                {
                    Console.WriteLine($"Vacation Start Date: {vacationStartDate}, Vacation End Date: {vacationEndDate}");
                    currentVacationCardIndex++;
                }
                else
                {
                    vacationErrors.Add($"Missing details on card vacationcard index {currentVacationCardIndex}");
                    Console.WriteLine($"Missing details on card vacationcard index {currentVacationCardIndex}");
                    currentVacationCardIndex++;
                }

            }

            if (vacationErrors.Count != 0)
            {
                throw new Exception($"Errors found:\n{string.Join("\n", vacationErrors)}");
            }


        });

    }

    public Task OpretFerie()
    {
        return Execute(async arguments =>
        {
            DateTime startDate = DateTime.Today.AddDays(14);
            DateTime endDate = startDate.AddDays(14); // 20 days + 13 = 33 days from today

            string dateRange = $"{startDate:dd-MM-yyyy} - {endDate:dd-MM-yyyy}";

            await _registerVacationButton.ClickAsync();
            await _vacationDatePicker.ClickAsync();
            //await _vacationDatePicker.PressSequentiallyAsync($"{startDate:dd-MM-yyyy}" + " -");
            //await _vacationDatePicker.ClickAsync();
            await Arguments.Page.Keyboard.PressAsync("ArrowDown");
            await Arguments.Page.Keyboard.PressAsync("Enter");
            await Arguments.Page.Keyboard.PressAsync("ArrowDown");
            await Arguments.Page.Keyboard.PressAsync("ArrowDown");
            await Arguments.Page.Keyboard.PressAsync("ArrowDown");
            await Arguments.Page.Keyboard.PressAsync("Enter");

            await _waitDOMContentLoaded;
            //check input field value
            await Expect(_vacationDatePicker).ToHaveValueAsync(dateRange);

            await _submitVacation.ClickAsync();

            await _waitCallResponseVacation200BFF;

            var vacationErrors = new List<string>();            

            var vacationCards = await _vacationCard.AllAsync();

            int currentVacationCardIndex = 0;
            foreach (var vacationCard in vacationCards)

            {
                var vacationCardToAndFrom = await _vacationCardDates.InnerTextAsync();
                await _vacationDetails.IsVisibleAsync();
                await _showVacationButton.ClickAsync();
                string vacationStartDate = await _vacationStartDate.InnerTextAsync();
                string vacationEndDate = await _vacationEndDate.InnerTextAsync();
                var culture = new CultureInfo("da-DK");
                
                string startDateStr = startDate.ToString("dd. MMMM yyyy", culture);
                string endDateStr = endDate.ToString("dd. MMMM yyyy", culture);

                if (!string.IsNullOrEmpty(vacationStartDate) && !string.IsNullOrEmpty(vacationEndDate))
                {

                    Console.WriteLine($"Vacation Start Date: {vacationStartDate}, Vacation End Date: {vacationEndDate}");
                    currentVacationCardIndex++;
                }
                if (vacationCardToAndFrom.Contains(startDateStr) && vacationCardToAndFrom.Contains(endDateStr))
                {
                    await Expect(_vacationStartDate)
                        .ToHaveTextAsync(new Regex($".*{Regex.Escape(startDateStr)}.*"));

                    await Expect(_vacationEndDate)
                        .ToHaveTextAsync(new Regex($".*{Regex.Escape(endDateStr)}.*"));
                }
                else
                {
                    vacationErrors.Add($"Missing details on card vacationcard index {currentVacationCardIndex}");
                    Console.WriteLine($"Missing details on card vacationcard index {currentVacationCardIndex}");
                    currentVacationCardIndex++;
                }

            }

            if (vacationErrors.Count != 0)
            {
                throw new Exception($"Errors found:\n{string.Join("\n", vacationErrors)}");
            }



        });

    }
    public Task SletFerie()
    {
        return Execute(async arguments =>
        {
            await Arguments.Page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.Load });
            await _vacationCard.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });

            await _waitLoadStateLoad;
            await _waitDOMContentLoaded;
            var vacationErrors = new List<string>();            
            
            
            var vacationCards = await _vacationCard.AllAsync();

            int currentVacationCardIndex = 0;
            foreach (var vacationCard in vacationCards)

            {
                await _deleteVacationButton.ClickAsync();
                
                await _modalDeleteVacationButton.ClickAsync();                
                await _waitDOMContentLoaded;
                await _deleteVacationConfirmButton.ClickAsync();


            }

            var remainingVacationCards = _vacationCard;

            await Expect(remainingVacationCards).ToHaveCountAsync(0);

            

        });

    }
}

