using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using MudBlazor;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.Container.BuilderExtensions;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.TestDataBuilder;
using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.BuilderMethodExtraction;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
using Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

namespace Star.CrossDomainTest.WebApp2.Components.Pages;

public partial class Home : ComponentBase
{
    private List<BuilderMethodDefinition> _builderMethodDefinitions = [];
    private List<BuilderMethodInvocation> _builderMethodInvocations = [];
    private List<Persona> _personas = [];
    private List<Persona> _historyItems = [];
    public List<TreeItemData<string>> TreeItems { get; set; } = new();

    [Inject]
    public required IJSRuntime JavaScriptExecutor { get; set; }

    [Inject]
    public required IDialogService DialogService { get; set; }

    [Inject]
    public required IPersonaProvider PersonaProvider { get; set; }

    [Inject]
    public required IBuilderMethodExtractor BuilderMethodExtractor { get; set; }

    [Inject]
    public required IBuilderInvoker BuilderInvoker { get; set; }

    protected override void OnInitialized()
    {

        _builderMethodDefinitions = BuilderMethodExtractor.Extract(typeof(TestPersonBuilder))
            .OrderBy(x => x.Name)
            .GroupBy(x => new { x.Name, x.ParentDomain })
            .Select(x => x.First())
            .ToList();

        var root = new TreeNode("Common", null);
        root.Expandable = true;
        root.Expanded = true;
        root.Children = new List<TreeItemData<string>>();
        TreeItems.Add(root);

        foreach (var methodDefinition in _builderMethodDefinitions.Where(x => x.ParentDomain is null))
        {
            root.Children.Add(new TreeNode(methodDefinition.Name, methodDefinition));
        }

        foreach (var group in _builderMethodDefinitions.Where(x => x.ParentDomain is not null).GroupBy(x => x.ParentDomain))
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

        _personas = GetPersonas().ToList();
    }

    public IEnumerable<Persona> GetPersonas()
    {
        yield return PersonaProvider.GetPersona(x => x.GetDagpengeModtager());
        yield return PersonaProvider.GetPersona(x => x.GetKontanthjaelpsmodtager());
        yield return PersonaProvider.GetPersona(x => x.GetSygedagpengemodtagerFraLedighed());
        yield return PersonaProvider.GetPersona(x => x.GetSelvforsoergende());
        yield return PersonaProvider.GetPersona(x => x.GetIndvandrereOmfattetAfIntroduktionsforloebet());
        yield return PersonaProvider.GetPersona(x => x.GetBeskaeftigede());
        yield return PersonaProvider.GetPersona(x => x.GetHjemrejseydelsesmodtager());
        yield return PersonaProvider.GetPersona(x => x.GetFleksJobAnsat());
        yield return PersonaProvider.GetPersona(x => x.GetFleksJobVisiteret());
    }

    private async Task AddBuilderMethod(TreeItemData<string> item)
    {
        if (item is TreeNode node && node.MethodDefinition is not null)
        {
            var options = new DialogOptions { MaxWidth = MaxWidth.Medium, FullWidth = true, CloseButton = true };

            BuilderMethodInvocation methodInput = new BuilderMethodInvocation
            {
                MethodId = node.MethodDefinition.UniqueId,
                MethodName = node.MethodDefinition.Name,
                Description = node.MethodDefinition.Description,
                Parameters = node.MethodDefinition.Parameters.Select(x => new TestDataBuilder.BuilderInvocation.ParameterValue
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

            _builderMethodInvocations.Add(methodInput);
        }
    }

    public async Task ModifyBuilderMethod(BuilderMethodInvocation builderMethodInput)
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

        _builderMethodInvocations.Replace(builderMethodInput, copyOfbuilderMethodInput);
    }

    public void UsePersona(Persona persona)
    {
        _builderMethodInvocations = persona.BuilderMethodInvocations.ToList();
    }

    public void RemoveBuilderMethod(BuilderMethodInvocation builderMethodInput)
    {
        _builderMethodInvocations.Remove(builderMethodInput);
    }

    public async Task Clear(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
    {
        if (await DialogService.ConfirmAsync("Confirmation", "Are you sure you want to clear your person?"))
        {
            _builderMethodInvocations.Clear();
        }
    }

    public async Task Build(Microsoft.AspNetCore.Components.Web.MouseEventArgs args)
    {
        var environmentBuilder = ContainerEnvironmentBuilderFactory.Create()
            .WithJobSearch()
            .WithEksternKommunikation()
            .WithEksterneData()
            .WithKomposit()
            .WithTaxonomy()
            .WithBorgerkommunikation()
            .WithVisiteringOgStatus()
            .WithKontaktforloeb()
            .WithBorgerindsats()
            .WithVirksomhedsindsats()
            .WithMatch()
            .WithYdelsesudstilling()
            .WithAuthAccessEngine()
            .WithMedlemskabstilknytning();

        IContainerEnvironment environment = await environmentBuilder.StartEnvironment(x => Task.CompletedTask);

        // Tasken kan ikke awaites direkte, da det giver deadlocks
        TestPerson testPerson = await Task.Run(() => BuilderInvoker.Invoke(_builderMethodInvocations, environment));

        _historyItems.Insert(0, PersonaBuilder.BuildPersona(_builderMethodInvocations.ToArray()));

        _builderMethodInvocations.Clear();

        await DialogService.ShowMessageBox("Info", "Person successfully created");
    }

    public async Task SavePerson(IEnumerable<BuilderMethodInvocation> builderMethodInvocations)
    {
        await SavePerson(PersonaBuilder.BuildPersona(builderMethodInvocations));
    }

    public async Task SavePerson(Persona persona)
    {
        await persona.Save(async (fileName, bytes) => await JavaScriptExecutor.InvokeVoidAsync("downloadFile", fileName, "application/json", Convert.ToBase64String(bytes)));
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
            return;
        }

        try
        {
            using var stream = file.OpenReadStream(maxAllowedSize: 10 * 1024 * 1024); // 10 MB
            Persona persona = await Persona.Load(stream);
            _builderMethodInvocations = persona.BuilderMethodInvocations.ToList();
        }
        catch (Exception ex)
        {
            await DialogService.ShowMessageBox("Error", ex.ToString());
        }
    }
}
