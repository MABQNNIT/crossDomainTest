using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Ui;

namespace Star.CrossDomainTest.Infrastructure.Facades.Vitas_ext.PageObjects;

public class KombitIdpSelectionPage : VitasPageObjectBase<KombitIdpSelectionPage>
{
    private readonly ILocator _idpCombobox;
    private readonly ILocator _okButton;

    public KombitIdpSelectionPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        _idpCombobox = Arguments.Page.Locator("select").First;
        _okButton = Arguments.Page.GetByRole(AriaRole.Button, new() { Name = "OK" });
    }

    public Task<KorsbaekLoginPage> SelectKorsbaekKommune()
    {
        return Execute(async arguments =>
        {
            await _idpCombobox.WaitForAsync(new() { Timeout = 10000 });
            await _idpCombobox.SelectOptionAsync(new SelectOptionValue { Label = "Korsbæk Kommune" });
            await _okButton.ClickAsync();
            await Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle, new() { Timeout = 15000 });
            return new KorsbaekLoginPage(arguments);
        });
    }
}




