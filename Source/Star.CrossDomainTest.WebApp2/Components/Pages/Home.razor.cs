using Microsoft.AspNetCore.Components;
using MudBlazor;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.CrossDomainTest.Infrastructure.Helpers.TestUtils;
using Star.CrossDomainTest.WebApp.BusinessLogic;
using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp2.Components.Pages;

public partial class Home : ComponentBase
{
    private List<BuilderMethodDefinition> _methodDefinitions = [];
    private List<MethodModel> _methods = [];
    private List<BuilderMethodInput> _builderMethodInputs = [];
    public List<TreeItemData<string>> TreeItems { get; set; } = new();

    [CascadingParameter]
    public required IMudDialogInstance MudDialog { get; set; }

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
    }

    private static object? GetDefaultValue(ParameterDefinitionModel parameterValue)
    {
        if (parameterValue.ParameterType.GetUnderlyingType().IsEnum && !parameterValue.IsNullable && (parameterValue.DefaultValue as int?) is null)
        {
            return parameterValue.ParameterType.GetCodeListItems().FirstOrDefault()?.Value;
        }

        return parameterValue.DefaultValue;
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
                    Value = GetDefaultValue(x),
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
        try
        {
            var environmentBuilder = ContainerEnvironmentBuilderFactory.Create();
            IContainerEnvironment environment = await environmentBuilder.StartEnvironment(x => Task.CompletedTask);

            // Tasken kan ikke awaites direkte, da det giver deadlocks

            TestPerson testPerson = await Task.Run(() => new BuilderInvoker().Invoke(_builderMethodInputs, environment));

            //TestPerson testPerson = await Task.Run(() => DataProvider.Build(_actions.ToArray()));

            //_history.Add(BuildPersona(_actions, testPerson.CivilRegistrationIdentifier));
            //_actions.Clear();
            //await JavaScriptExecutor!.InvokeVoidAsync("showMessageBox", "Person successfully created");
        }
        catch (Exception ex)
        {
            //await JavaScriptExecutor!.InvokeVoidAsync("alert", ex.Message);
        }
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
}



