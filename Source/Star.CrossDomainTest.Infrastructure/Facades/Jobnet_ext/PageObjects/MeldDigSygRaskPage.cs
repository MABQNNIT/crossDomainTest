using Microsoft.Playwright;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class MeldDigSygRaskPage : JobnetPageObjectWithMenuBase<MeldDigSygRaskPage>
{
    private readonly ILocator _meldDigSygRaskButton, _meldDigRaskButton, _gemOgFortsaetButton, _bekraeftRaskmeldingButton, _fortsaetButton,
                                _meldDigSygButton, _nejTilBeskaeftigelseRadioButton, _jaTilBeskaeftigelseRadioButton,
                                _meldDigSygGemOgFortsaetButton, _meldDigSygMeldDigSygButton, _meldDigSygAfslutButton;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded,
        _waitCallResponseOccupationSearch200BFF, _waitCallResponseGetPostalDistricy200BFF,
        _waitLoadStateLoad;

    public MeldDigSygRaskPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _meldDigSygRaskButton = Arguments.Page.GetByRole(AriaRole.Link, new() { Name = "Meld dig syg/rask" });

        //waits
        _waitLoadStateLoad = Arguments.Page.WaitForLoadStateAsync(LoadState.Load);
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

        //_meldDigRaskButton = Arguments.Page.GetByName("Meld dig rask");
        _meldDigRaskButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Meld dig rask" });
        _gemOgFortsaetButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Gem og fortsæt" });
        _bekraeftRaskmeldingButton = Arguments.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Button, new() { Name = "Meld dig rask" });
        _fortsaetButton = Arguments.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Button, new() { Name = "Fortsæt" });

        _meldDigSygButton = Arguments.Page.GetByTestId("btn-report-illness");
        _nejTilBeskaeftigelseRadioButton = Arguments.Page.GetByRole(AriaRole.Radio, new() { Name = "Nej" });
        _meldDigSygGemOgFortsaetButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Gem og fortsæt" });
        _meldDigSygMeldDigSygButton = Arguments.Page.GetByRole(AriaRole.Dialog).GetByRole(AriaRole.Button, new() { Name = "Meld dig syg" });
        _meldDigSygAfslutButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "Afslut" });
    }

    public Task<MeldDigSygRaskPage> ClickMeldDigSygButton()
    {
        return Execute(async arguments =>
        {
            await _meldDigSygButton.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> VaelgNejTilBeskaeftigelseButton()
    {
        return Execute(async arguments =>
        {
            await _nejTilBeskaeftigelseRadioButton.CheckAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> ClickMeldDigSygGemOgFortsaetButton()
    {
        return Execute(async arguments =>
        {
            await _meldDigSygGemOgFortsaetButton.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> ClickMeldDigSygMeldDigSygButton()
    {
        return Execute(async arguments =>
        {
            await _meldDigSygMeldDigSygButton.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> ClickMeldDigSygAfslutButton()
    {
        return Execute(async arguments =>
        {
            await _meldDigSygAfslutButton.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> ClickMeldDigRaskButton()
    {
        return Execute(async arguments =>
        {
            await _meldDigRaskButton.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> ClickGemOgFortsaetButton()
    {
        return Execute(async arguments =>
        {
            await _waitDOMContentLoaded; // Vent paa at GUI-elementet er synligt
            await _gemOgFortsaetButton.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> ClickBekraeftRaskmeldingButton()
    {
        return Execute(async arguments =>
        {
            await _waitDOMContentLoaded; // Vent paa at GUI-elementet er synligt
            await _bekraeftRaskmeldingButton.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

    public Task<MeldDigSygRaskPage> ClickFortsaetButton()
    {
        return Execute(async arguments =>
        {
            await _waitDOMContentLoaded; // Vent paa at GUI-elementet er synligt
            await _fortsaetButton.ClickAsync();
            return new MeldDigSygRaskPage(Arguments);
        });
    }

}

