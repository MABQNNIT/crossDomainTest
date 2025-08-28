//namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

//public interface IContainerEnvironmentCustomizations
//{
//    void Add(ContainerEnvironmentName containerEnvironmentName, Func<WebApiBuilderBase, WebApiBuilderBase> customization);
//    WebApiBuilderBase Apply(ContainerEnvironmentName containerEnvironmentName, WebApiBuilderBase builder);
//}

//public class ContainerEnvironmentCustomizations : IContainerEnvironmentCustomizations
//{
//    private readonly Dictionary<ContainerEnvironmentName, List<Func<WebApiBuilderBase, WebApiBuilderBase>>> _cutomizationActions = new();

//    public void Add(ContainerEnvironmentName containerEnvironmentName, Func<WebApiBuilderBase, WebApiBuilderBase> customization)
//    {
//        if (_cutomizationActions.ContainsKey(containerEnvironmentName))
//        {
//            _cutomizationActions[containerEnvironmentName].Add(customization);
//        }
//        else
//        {
//            _cutomizationActions[containerEnvironmentName] = [customization];
//        }
//    }

//    public WebApiBuilderBase Apply(
//        ContainerEnvironmentName containerEnvironmentName,
//        WebApiBuilderBase builder)
//    {
//        if (_cutomizationActions.TryGetValue(ContainerEnvironmentName.All, out var actions))
//        {
//            foreach (var action in actions)
//            {
//                builder = action.Invoke(builder);
//            }
//        }

//        if (_cutomizationActions.TryGetValue(containerEnvironmentName, out var environmentActions))
//        {
//            foreach (var action in environmentActions)
//            {
//                builder = action.Invoke(builder);
//            }
//        }

//        return builder;
//    }
//}
