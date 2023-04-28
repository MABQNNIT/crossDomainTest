using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Star.CrossDomainTest.WebApp.BusinessLogic;
using Star.CrossDomainTest.WebApp.DomainModel;
using System.Text;
using System.Text.Json;

namespace Star.CrossDomainTest.WebApp.Pages
{
    public partial class Index : ComponentBase
    {
        private List<MethodDefinitionModel> _methods = new List<MethodDefinitionModel>();
        private MethodModel _currentModel = GetNullMethod();
        private List<BuilderActionModel> _actions = new List<BuilderActionModel>();
        private List<PersonaModel> _personas = new List<PersonaModel>();
        private bool _loading = true;

        [Inject]
        public IJSRuntime JavaScriptExecutor { get; set; }

        protected override void OnInitialized()
        {
            var dataProvider = new DataProvider();

            _methods = dataProvider.GetMethodDefinitions().ToList();
            _methods.Insert(0, GetDefaultMethodDefinition());
            _personas = dataProvider.GetPersonas().ToList();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await Task.Run(() => EnvironmentLoader.Load());
                _loading = false;
                StateHasChanged();
            }
        }

        private async Task Build()
        {
            try
            {
                // Tasken kan ikke awaites direkte, da det giver deadlocks
                await Task.Run(() => new DataProvider().Build(_actions.ToArray()));

                _actions.Clear();
                await JavaScriptExecutor.InvokeVoidAsync("alert", "Person successfully created");
            }
            catch (Exception ex)
            {
                await JavaScriptExecutor.InvokeVoidAsync("alert", ex.Message);
            }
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
            await JavaScriptExecutor.InvokeVoidAsync("resetActionPickerDropdown");
            _currentModel = GetNullMethod();
        }

        private Task OnEditActionDialogSubmitted()
        {
            _currentModel = GetNullMethod();
            return Task.CompletedTask;
        }

        private async Task SavePersona()
        {
            var methodCalls = _actions.Select(x => x.Method).ToList();

            string? name = await JavaScriptExecutor.InvokeAsync<string?>("prompt", "Please provide a name for the persona");
            if (name == null)
            {
                return;
            }

            PersonaModel persona = new PersonaModel
            {
                MethodCalls = methodCalls,
                Cpr = methodCalls.SelectMany(x => x.Arguments).FirstOrDefault(x => x.Name == "cpr")?.Value ?? string.Empty,
                Name = name,
                Age = 0
            };

            string json = JsonSerializer.Serialize(persona);
            var bytes = Encoding.UTF8.GetBytes(json);
            var fileStream = new MemoryStream(bytes);
            var fileName = $"{name}.json";

            using DotNetStreamReference streamReference = new DotNetStreamReference(stream: fileStream);
            await JavaScriptExecutor.InvokeVoidAsync("downloadFileFromStream", fileName, streamReference);
        }

        private async Task UploadPersona(InputFileChangeEventArgs e)
        {
            using StreamReader streamReader = new StreamReader(e.File.OpenReadStream());
            string json = await streamReader.ReadToEndAsync();

            PersonaModel persona = JsonSerializer.Deserialize<PersonaModel>(json) ?? throw new ApplicationException("Unable to deserialize");
            _personas.Add(persona);
        }

        private void OnActionChanged(ChangeEventArgs eventArgs)
        {
            var method = _methods.Single(x => x.Id == eventArgs.Value as string);

            _currentModel = MapMethodModel(method);
        }

        private void ApplyPersona(Guid personaId)
        {
            PersonaModel persona = _personas.Single(x => x.Id == personaId);
            _actions = persona.MethodCalls
                .Select(x => new BuilderActionModel
                {
                    Id = Guid.NewGuid(),
                    Method = x
                }).ToList();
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
