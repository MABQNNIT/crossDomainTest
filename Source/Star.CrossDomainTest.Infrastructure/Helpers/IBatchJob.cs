using Star.Foundation.Framework.Cqs.BatchJob;
using System.Threading.Tasks;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;

namespace Star.CrossDomainTest.Infrastructure.Helpers
{
    public interface IBatchJob
    {
        string Name { get; }
        Task<ReturnCode> Execute(ContainerEnvironmentBuilder containerEnvironmentBuilder);
    }
}