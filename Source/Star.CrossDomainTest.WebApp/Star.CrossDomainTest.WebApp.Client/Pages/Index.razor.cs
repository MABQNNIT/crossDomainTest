using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Star.CrossDomainTest.WebApp.Shared;
using System.Net.Http.Json;

namespace Star.CrossDomainTest.WebApp.Client.Pages
{
    public partial class Index : ComponentBase
    {
        private List<MethodDefinitionModel> _methods = new List<MethodDefinitionModel>();
        private MethodModel _currentModel = GetNullMethod();
        private List<BuilderActionModel> _actions = new List<BuilderActionModel>();
        private List<PersonaModel> _personas = new List<PersonaModel>();

        [Inject]
        public HttpClient Http { get; set; }

        [Inject]
        public IJSRuntime JSRuntime { get; set; }

        protected override async Task OnInitializedAsync()
        {
            List<MethodDefinitionModel> methods = (await Http.GetFromJsonAsync<List<MethodDefinitionModel>>("GetMethodDefinitions")).ToList();
            methods.Insert(0, GetDefaultMethodDefinition());
            _methods = methods;

            _personas = await Http.GetFromJsonAsync<List<PersonaModel>>("GetPersonas");
        }

        private async void Build()
        {
            var response = await Http.PostAsJsonAsync("Build", _actions);

            var body = await response.Content.ReadAsStringAsync();
            response.EnsureSuccessStatusCode();
        }

        private void ShowModal()
        {
            StateHasChanged();
        }

        private void RemoveAction(string methodId)
        {
            _actions.RemoveAll(x => x.Method.MethodId == methodId);
        }

        private void SetCurrentAction(Guid actionId)
        {
            _currentModel = _actions.Single(x => x.Id == actionId).Method;
        }

        private async Task OnAddActionDialogSubmitted()
        {
            _actions.Add(new BuilderActionModel { Id = Guid.NewGuid(), Method = _currentModel });
            await JSRuntime.InvokeVoidAsync("resetActionPickerDropdown");
            _currentModel = GetNullMethod();
        }

        private void OnEditActionDialogSubmitted()
        {
            _currentModel = GetNullMethod();
        }

        private void OnActionChanged(ChangeEventArgs eventArgs)
        {
            var method = _methods.Single(x => x.Id == eventArgs.Value as string);

            _currentModel = MapMethodModel(method);
        }

        private void ApplyPersona(Guid personaId)
        {
            PersonaModel persona = _personas.Single(x => x.Id == personaId);
            _actions = persona.Actions.ToList();
        }

        private static MethodModel MapMethodModel(MethodDefinitionModel method)
        {
            return new MethodModel
            {
                MethodId = method.Id,
                MethodName = method.Name,
                Arguments = method.Parameters.Select(x => new MethodArgumentModel
                {
                    Name = x.Name,
                    Value = x.DefaultValue?.ToString(),
                    IsCodeList = x.IsCodeList,
                    CodeListItems = x.CodeListItems
                }).ToList(),
            };
        }

        private static MethodModel GetNullMethod()
        {
            return MapMethodModel(GetDefaultMethodDefinition());
        }

        private static MethodDefinitionModel GetDefaultMethodDefinition()
        {
            return new MethodDefinitionModel
            {
                Id = "NULL",
                FullName = "Choose an action",
                Name = "Choose an action",
                Parameters = Enumerable.Empty<ParameterDefinitionModel>()
            };
        }
    }
}
