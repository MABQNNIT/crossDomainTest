using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Playwright;
using static System.Net.Mime.MediaTypeNames;
using System.Net.NetworkInformation;

namespace Star.CrossDomainTest.Infrastructure.Facades.Jobnet_ext.PageObjects;

public class JoblogPage : JobnetPageObjectWithMenuBase<DineCvOplysningerPage>
{
    private readonly ILocator 


    public JoblogPage(UiTestArguments uiTestArguments) : base(uiTestArguments)
    {
        