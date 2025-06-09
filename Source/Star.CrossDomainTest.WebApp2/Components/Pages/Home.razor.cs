using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MudBlazor;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.WebApp.BusinessLogic;
using Star.CrossDomainTest.WebApp.DomainModel;
using System.Text;
using System.Text.Json;

namespace Star.CrossDomainTest.WebApp2.Components.Pages;

public partial class Home : ComponentBase
{
    private List<BuilderMethodDefinition> _methodDefinitions = [];
    private List<BuilderMethodInput> _builderMethodInputs = [];
    private List<Persona> _personas = [];
    private List<HistoryItem> _historyItems = [];
    public List<TreeItemData<string>> TreeItems { get; set; } = new();

    [Inject]
    public required IJSRuntime JavaScriptExecutor { get; set; }

    [Inject]
    public required IDialogService DialogService { get; set; }

    protected override void OnInitialized()
    {
        _methodDefinitions = BuilderMethodExtractor.Extract(typeof(TestPersonBuilder))
            .OrderBy(x => x.Name)
            .GroupBy(x => new { x.Name, x.ParentDomain })
            .Select(x => x.First())
            .ToList();

        var root = new TreeNode("Common", null);
        root.Expandable = true;
        root.Expanded = true;
        root.Children = new List<TreeItemData<string>>();
        TreeItems.Add(root);

        foreach (var methodDefinition in _methodDefinitions.Where(x => x.ParentDomain is null))
        {
            root.Children.Add(new TreeNode(methodDefinition.Name, methodDefinition));
        }

        foreach (var group in _methodDefinitions.Where(x => x.ParentDomain is not null).GroupBy(x => x.ParentDomain))
        {
            var domainRoot = new TreeNode(group.Key.ToString(), null);
            domainRoot.Expandable = true;
            domainRoot.Expanded = false;
            domainRoot.Children = new List<TreeItemData<string>>();
            TreeItems.Add(domainRoot);

            foreach (var methodDefinition in group)
            {
                domainRoot.Children.Add(new TreeNode(methodDefinition.Name, methodDefinition));
            }
        }



        _personas.Add(new Persona
        {
            Name = "Dennis",
            Description = "Dagpengemodtager",
            BuilderMethodInputs = []
        });

        _personas.Add(new Persona
        {
            Name = "Konnie",
            Description = "Kontanthjælpsmodtager",
            BuilderMethodInputs = []
        });

        _personas.Add(new Persona
        {
            Name = "Susanne",
            Description = "Sygedagpengemodtager",
            BuilderMethodInputs = []
        });
    }

    private async Task OnTreeItemClick(TreeItemData<string> item)
    {
        if (item is TreeNode node && node.MethodDefinition is not null)
        {
            var options = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseButton = true };

            BuilderMethodInput methodInput = new BuilderMethodInput
            {
                MethodId = node.MethodDefinition.UniqueId,
                MethodName = node.MethodDefinition.Name,
                Description = node.MethodDefinition.Description,
                Parameters = node.MethodDefinition.Parameters.Select(x => new WebApp.BusinessLogic.ParameterValue
                {
                    Name = x.Name,
                    Value = DefaultValueProvider.GetDefaultValue(x),
                    Required = !x.IsNullable,
                    Type = x.ParameterType
                }).ToList(),
                Application = node.MethodDefinition.ParentDomain
            };

            var parameters = new DialogParameters
            {
                { "Method", methodInput }
            };
            IDialogReference reference = await DialogService.ShowAsync<BuilderActionEditorDialog>(node.MethodDefinition.Description, parameters, options);

            DialogResult? dialogResult = await reference.Result;

            if (dialogResult is null || dialogResult.Canceled)
            {
                return;
            }

            _builderMethodInputs.Add(methodInput);
        }
    }

    public async Task OnMethodInputClick(BuilderMethodInput builderMethodInput)
    {
        var copyOfbuilderMethodInput = builderMethodInput.Clone();

        var parameters = new DialogParameters
        {
            { "Method", copyOfbuilderMethodInput }
        };
        DialogOptions options = new() { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseButton = true };
        IDialogReference reference = await DialogService.ShowAsync<BuilderActionEditorDialog>(builderMethodInput.Description, parameters, options);

        DialogResult? dialogResult = await reference.Result;

        if (dialogResult is null || dialogResult.Canceled)
        {
            return;
        }

        _builderMethodInputs.Replace(builderMethodInput, copyOfbuilderMethodInput);
    }

    public void RemoveBuilderMethodInput(BuilderMethodInput builderMethodInput)
    {
        _builderMethodInputs.Remove(builderMethodInput);
    }

    public async Task Clear(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
    {
        if (await DialogService.ConfirmAsync("Confirmation", "Are you sure you want to clear your person?"))
        {
            _builderMethodInputs.Clear();
        }
    }

    public async Task Build(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
    {
        var environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
            .WithVisiteringOgStatus();
        //.WithBorgerkommunikation();
        IContainerEnvironment environment = await environmentBuilder.StartEnvironment(x => Task.CompletedTask);

        // Tasken kan ikke awaites direkte, da det giver deadlocks
        TestPerson testPerson = await Task.Run(() => new BuilderInvoker().Invoke(_builderMethodInputs, environment));

        _historyItems.Insert(0, new HistoryItem
        {
            Name = "TODO",
            Description = "TODO",
            BuilderMethodInputs = _builderMethodInputs.ToArray()
        });

        _builderMethodInputs.Clear();

        await DialogService.ShowMessageBox("Info", "Person successfully created");
    }

    public async Task SavePerson(IEnumerable<BuilderMethodInput> builderMethodInputs)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
        options.Converters.Add(new TypeJsonConverter());

        string json = JsonSerializer.Serialize(builderMethodInputs, options);
        byte[] fileBytes = Encoding.UTF8.GetBytes(json);
        string fileName = "person.json";

        await JavaScriptExecutor.InvokeVoidAsync("downloadFile", fileName, "application/json", Convert.ToBase64String(fileBytes));
    }

    public class TreeNode : TreeItemData<string>
    {
        public BuilderMethodDefinition? MethodDefinition { get; }

        public TreeNode(string text, BuilderMethodDefinition? methodDefinition) : base(text)
        {
            Text = text;
            MethodDefinition = methodDefinition;
        }
    }

    private async Task UploadPerson(IBrowserFile file)
    {
        if (file == null || file.ContentType != "application/json")
        {
            // evt. vis fejlmeddelelse
            return;
        }

        using var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024); // 10 MB
        using var reader = new StreamReader(stream);
        var json = await reader.ReadToEndAsync();

        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new TypeJsonConverter());


            var inputs = JsonSerializer.Deserialize<BuilderMethodInput[]>(json, options);

            _builderMethodInputs = inputs.ToList();
        }
        catch (Exception ex)
        {
            await DialogService.ShowMessageBox("Error", ex.ToString());
        }
    }
}
