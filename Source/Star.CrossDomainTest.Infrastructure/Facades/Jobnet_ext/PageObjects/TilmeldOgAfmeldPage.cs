using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class TilmeldOgAfmeldPage : JobnetPageObjectWithMenuBase<TilmeldOgAfmeldPage>
{
    private readonly ILocator _enrollmentStatus, _enrollmentCard, _enrollAndDisenrollButton, _enrollmentModal;

    private readonly Task _waitNetworkIdle, _waitDOMContentLoaded, _waitCallResponseOccupationSearch200BFF, _waitCallResponseGetPostalDistricy200BFF;

    public TilmeldOgAfmeldPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //tilmeldingside og modal
        _enrollmentStatus = Arguments.Page.Locator("[data-testid='enrollment-availability-list.Din status.value']"); //TODO: sæt id i jobnet kode
        _enrollmentCard = Arguments.Page.Locator(".card-content");
        _enrollAndDisenrollButton = _enrollmentCard.GetByRole(AriaRole.Button);
        _enrollmentModal = Arguments.Page.Locator("[class='modal-body']");


        //waits
        _waitNetworkIdle = Arguments.Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        _waitDOMContentLoaded = Arguments.Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _waitCallResponseOccupationSearch200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("/bff/OccupationSearch?") && response.Status == 200);
        _waitCallResponseGetPostalDistricy200BFF = Arguments.Page.WaitForResponseAsync(response => response.Url.Contains("bff/EksterneData/GetPostalDistricts?") && response.Status == 200);
    }

    public Task TilmeldTestBorger()
    {
        return Execute(async arguments =>
        {
            Expect(_enrollmentStatus).ToBeVisibleAsync();
            var enrollmentStatusText = _enrollmentStatus.InnerTextAsync().ToString();
            Assert.IsNotEmpty(enrollmentStatusText);
            Assert.IsNotNull(enrollmentStatusText);

            Expect(_enrollAndDisenrollButton).ToBeVisibleAsync();
            _enrollAndDisenrollButton.ClickAsync();


        });
    }

}

