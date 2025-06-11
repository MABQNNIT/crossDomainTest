using MudBlazor;
using Star.CrossDomainTest.WebApp2.Components;

namespace Star.CrossDomainTest.WebApp2
{
    public static class Extensions
    {
        public static async Task<bool> ConfirmAsync(this IDialogService dialogService, string title, string message)
        {
            var parameters = new DialogParameters
            {
                { "Message", "Are you sure you want to clear your person?" },
            };
            IDialogReference reference = await dialogService.ShowAsync<ConfirmDialog>("Confirmation", parameters, new DialogOptions { CloseButton = true });

            DialogResult? result = await reference.Result;

            return result?.Canceled == false;
        }
    }
}
