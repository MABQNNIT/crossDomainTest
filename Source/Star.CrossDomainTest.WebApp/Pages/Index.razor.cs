using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.WebApp.BusinessLogic;
using Star.CrossDomainTest.WebApp.DomainModel;
using Star.CrossDomainTest.WebApp.Helpers;
using Star.Foundation.Framework.Utilities;
using System.Text;
using System.Text.Json;

namespace Star.CrossDomainTest.WebApp.Pages
{
    public partial class Index : ComponentBase
    {
        private List<MethodDefinitionModel> _methodDefinitions = new();
        private MethodModel _currentMethod = GetNullMethod();
        private List<BuilderActionModel> _actions = new();
        private List<PersonaModel> _personas = new();
        private readonly List<PersonaModel> _history = new();
        private bool _loading = true;
        private List<WebApiEndpoint> _webApiEndpoints = new();
        private Guid? _parentActionId = null;

        [Inject]
        public IJSRuntime? JavaScriptExecutor { get; set; }

        [Inject]
        public IPersonaProvider? PersonaProvider { get; set; }

        [Inject]
        public IPersonBuilder PersonBuilder { get; set; }

        protected override void OnInitialized()
        {
            _methodDefinitions = MethodDefinitionProvider.GetMethodDefinitions().OrderBy(x => x.Name).ToList();
            _methodDefinitions.Insert(0, GetDefaultMethodDefinition());
            _personas = PersonaProvider.GetPersonas().ToList();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                await Task.Run(EnvironmentLoader.Load);
                var environment = EnvironmentLoader.GetEnvironment();
                _webApiEndpoints = environment.GetWebApiEndpoints().ToList();
                _loading = false;

                StateHasChanged();
            }
        }

        private async Task Build()
        {
            try
            {
                // Tasken kan ikke awaites direkte, da det giver deadlocks
                TestPerson testPerson = await Task.Run(() => PersonBuilder.Build(_actions.ToArray()));

                _history.Add(BuildPersona(_actions, testPerson.CivilRegistrationIdentifier));
                _actions.Clear();
                await JavaScriptExecutor!.InvokeVoidAsync("showMessageBox", "Person successfully created");
            }
            catch (Exception ex)
            {
                await JavaScriptExecutor!.InvokeVoidAsync("alert", ex.Message);
            }
        }

        private void ShowModal()
        {
            StateHasChanged();
        }

        private void ShowModal2(Guid parentActionId)
        {
            //TODO: 
            _methodDefinitions = _methodDefinitions.Single(m => m.Name == "WithCv").SubMethods.ToList();
            _methodDefinitions.Insert(0, GetDefaultMethodDefinition());

            _parentActionId = parentActionId;
            StateHasChanged();
        }

        private void RemoveAction(string methodId)
        {
            _actions.RemoveAll(x => x.Method.MethodId == methodId);
        }

        private void SetCurrentAction(Guid actionId)
        {
            _currentMethod = _actions.Single(x => x.Id == actionId).Method;
        }

        private async Task OnAddActionDialogSubmitted()
        {
            var parentActionId = _parentActionId;
            if (_parentActionId.HasValue)
            {
                _actions.Single(x => x.Id == _parentActionId.Value).SubActions.Add(new BuilderActionModel { Id = Guid.NewGuid(), Method = _currentMethod, AllowSubActions = false });
                _parentActionId = null;

                OnInitialized();
            }
            else
            {
                _actions.Add(new BuilderActionModel { Id = Guid.NewGuid(), Method = _currentMethod, AllowSubActions = _currentMethod.AllowSubMethods });
            }

            await JavaScriptExecutor!.InvokeVoidAsync("resetActionPickerDropdown");
            _currentMethod = GetNullMethod();
        }

        private Task OnEditActionDialogSubmitted()
        {
            _currentMethod = GetNullMethod();
            return Task.CompletedTask;
        }

        private static PersonaModel BuildPersona(IEnumerable<BuilderActionModel> actions, string? cpr)
        {
            List<MethodModel> methodCalls = actions.Select(x => x.Method).ToList();

            string? fullName = methodCalls.FirstOrDefault(x => x.MethodName.In(nameof(TestPersonBuilder.WithPersonName)))?.Arguments.Select(x => x.Value).StringJoin(" ");
            string? specifiedCpr = methodCalls.FirstOrDefault(x => x.MethodName == nameof(TestPersonBuilder.WithCpr))?.Arguments.First().Value;
            int? specifiedAge = GetSpecifiedAge(methodCalls);

            return new PersonaModel
            {
                Id = Guid.NewGuid(),
                MethodCalls = methodCalls,
                Cpr = cpr ?? specifiedCpr,
                Name = fullName ?? "Noname",
                Age = specifiedAge ?? AgeAndDateOfBirthCalculator.GetAge(cpr)
            };
        }

        private static int? GetSpecifiedAge(List<MethodModel> methodCalls)
        {
            string? value = methodCalls.FirstOrDefault(x => x.MethodName == nameof(TestPersonBuilder.WithAge))?.Arguments.First().Value;
            if (value == null)
            {
                return null;
            }

            return int.Parse(value);
        }

        private async Task SavePersona()
        {
            List<MethodModel> methodCalls = _actions.Select(x => x.Method).ToList();

            var persona = BuildPersona(_actions, null);

            string json = JsonSerializer.Serialize(persona);
            var bytes = Encoding.UTF8.GetBytes(json);
            var fileStream = new MemoryStream(bytes);
            var fileName = $"{persona.Name}.json";

            using DotNetStreamReference streamReference = new DotNetStreamReference(stream: fileStream);
            await JavaScriptExecutor!.InvokeVoidAsync("downloadFileFromStream", fileName, streamReference);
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
            MethodDefinitionModel method = _methodDefinitions.Single(x => x.Id == eventArgs.Value as string);

            _currentMethod = MapMethodModel(method);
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

        private void ApplyPreviouslyBuiltPerson(Guid personaId)
        {
            PersonaModel persona = _history.Single(x => x.Id == personaId);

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
                Description = method.Description,
                AllowSubMethods = method.Parameters.Any(x => x.IsSubBuilderAction),
                Arguments = method.Parameters.Select(x => new MethodArgumentModel
                {
                    Name = x.Name,
                    Value = x.DefaultValue?.ToString(),
                    IsCodeList = x.IsCodeList,
                    CodeListItems = x.CodeListItems,
                    Visible = !x.IsSubBuilderAction,
                    InputType = ResolveInputType( x.ParameterType)
                }).ToList(),
            };
        }

        private static string ResolveInputType(Type parameterType)
        {
            if(parameterType.In(typeof(DateTime), typeof(DateTime?)))
            {
                return "date";
            }
            else if(parameterType.In(typeof(int), typeof(int?), typeof(long), typeof(long?), typeof(float), typeof(float?), typeof(double), typeof(double?), typeof(decimal), typeof(decimal?)))
            {
                return "number";
            }
            else
            {
                return "text";
            }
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
                Parameters = Enumerable.Empty<ParameterDefinitionModel>(),
                Description = null,
                SubMethods = Enumerable.Empty<MethodDefinitionModel>()
            };
        }
    }
}
