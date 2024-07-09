using MassTransit.Contracts.Conductor;
using Microsoft.CodeAnalysis.Differencing;
using Microsoft.Playwright;
using NetTopologySuite.Geometries.Utilities;
using Newtonsoft.Json.Linq;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class FindJobLoggedIn : JobnetPageObjectWithMenuBase<FindJobLoggedIn>
{
    private readonly ILocator _yourJobnetTopmenu, _joblogTopmenu, _savedJobTopmenu, _findJobTopmenu;
    public FindJobLoggedIn(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        //topmenu-punkter:
        _yourJobnetTopmenu = Arguments.Page.GetByTestId("link-ditjobnet-topmenu");
        _joblogTopmenu = Arguments.Page.GetByTestId("link-joblog-topmenu");
        _savedJobTopmenu = Arguments.Page.GetByTestId("link-gemt-topmenu");
        _findJobTopmenu = Arguments.Page.GetByTestId("link-findjob-topmenu");

    }
    public Task<DitJobnetPage> OpenDitJobnet()
    {
        return Execute(async arguments =>
        {
            await _yourJobnetTopmenu.ClickAsync();
            return new DitJobnetPage(Arguments);
        });
    }
    public Task<DitJobnetPage> OpenJoblog()
    {
        return Execute(async arguments =>
        {
            await _joblogTopmenu.ClickAsync();
            return new DitJobnetPage(Arguments);
        });
    }
    public Task<DitJobnetPage> OpenGemteJob()
    {
        return Execute(async arguments =>
        {
            await _savedJobTopmenu.ClickAsync();
            return new DitJobnetPage(Arguments);
        });
    }
    public Task<DitJobnetPage> OpenFinJob()
    {
        return Execute(async arguments =>
        {
            await _findJobTopmenu.ClickAsync();
            return new DitJobnetPage(Arguments);
        });
    }
    public Task AcceptCookies()
    {
        if (!Arguments.IsHeadLess)
        {
        }

        return Task.CompletedTask;
    }
}
