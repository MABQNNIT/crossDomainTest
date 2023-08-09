using Star.Foundation.Framework.Cqs.BatchJob;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers;

public interface IBatchJob
{
    string Name { get; }
    Task<ReturnCode> Execute(IContainerEnvironmentBuilder containerEnvironmentBuilder);
}