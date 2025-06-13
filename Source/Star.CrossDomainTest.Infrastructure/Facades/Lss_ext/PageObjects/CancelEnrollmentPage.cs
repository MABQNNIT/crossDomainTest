using Microsoft.Playwright;
using Star.CrossDomainTest.Infrastructure.Facades.Lss.PageObjects;

namespace Star.CrossDomainTest.Infrastructure.Facades.Lss_ext.PageObjects;

public class CancelEnrollmentPage : LssPageObjectBase<CancelEnrollmentPage>
{
    public CancelEnrollmentPage(UiTestArguments arguments) : base(arguments)
    {
    }

    public Task<StatusPage> CancelEnrollment(int removalReason = 1)
    {
        return Execute(async arguments =>
        {
            // Set removal date to today
            await arguments.Page.GetById("removalDate").FillAsync(DateTime.Today.ToString("dd-MM-yyyy"));

            // Set removal reason
            await arguments.Page.GetById("removalCause").SelectOptionAsync(new SelectOptionValue { Value = removalReason.ToString() });

            // Click OK button
            await arguments.Page.GetByRole(AriaRole.Button, new() { Name = "OK" }).ClickAsync();

            return new StatusPage(arguments);
        });
    }
}