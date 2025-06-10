using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.JobnetClassic_ext.PageObjects;

public class UnemploymentDeregistrationFlowPage : JobnetClassicPageObjectBase<UnemploymentDeregistrationFlowPage>
{
    private readonly ILocator _nextButton;
    private readonly ILocator _foundJobRadio;
    private readonly ILocator _startedEducationRadio;
    private readonly ILocator _maternityLeaveRadio;
    private readonly ILocator _retiredRadio;
    private readonly ILocator _earlyRetirementRadio;

    public UnemploymentDeregistrationFlowPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _nextButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Næste" });

        // Deregistration reason radio buttons
        _foundJobRadio = Arguments.Page.Locator("#removalCauseType1"); // Found full-time job
        _startedEducationRadio = Arguments.Page.Locator("#removalCauseType4"); // Started education on SU
        _maternityLeaveRadio = Arguments.Page.Locator("#removalCauseType7"); // Maternity leave
        _retiredRadio = Arguments.Page.Locator("#removalCauseType9"); // Retired
        _earlyRetirementRadio = Arguments.Page.Locator("#removalCauseType11"); // Early retirement
    }

    public async Task<UnemploymentDeregistrationFlowPage> SelectDeregistrationReasonAndContinue(string reason = "job")
    {
        switch (reason.ToLower())
        {
            case "job":
                await _foundJobRadio.ClickAsync();
                Console.WriteLine("Selected: Jeg har fået arbejde på fuld tid i mindst 14 dage");
                break;
            case "education":
                await _startedEducationRadio.ClickAsync();
                Console.WriteLine("Selected: Jeg er begyndt på uddannelse på SU");
                break;
            case "maternity":
                await _maternityLeaveRadio.ClickAsync();
                Console.WriteLine("Selected: Jeg er på barsel");
                break;
            case "retired":
                await _retiredRadio.ClickAsync();
                Console.WriteLine("Selected: Jeg er gået på pension");
                break;
            case "earlyretirement":
                await _earlyRetirementRadio.ClickAsync();
                Console.WriteLine("Selected: Jeg er gået på efterløn");
                break;
            default:
                await _foundJobRadio.ClickAsync();
                Console.WriteLine("Selected: Jeg har fået arbejde på fuld tid i mindst 14 dage (default)");
                break;
        }

        await _nextButton.ClickAsync();
        await Task.Delay(2000);

        return this;
    }
}