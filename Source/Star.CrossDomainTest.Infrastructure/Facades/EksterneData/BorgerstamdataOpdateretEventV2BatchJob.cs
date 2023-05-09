using Star.CrossDomainTest.Infrastructure.Helpers;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Cqs.BatchJob;
using System;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Facades.EksterneData;

//TODO: Hvorfor er batchjob versioneret?
public class BorgerstamdataOpdateretEventV2BatchJob : IBatchJob
{
    private readonly ICorrelationIdCollector _correlationIdCollector;

    public BorgerstamdataOpdateretEventV2BatchJob(ICorrelationIdCollector correlationIdCollector)
    {
        _correlationIdCollector = correlationIdCollector;
    }

    public string Name => "BorgerstamdataOpdateretEventV2";

    public async Task<ReturnCode> Execute(ContainerEnvironmentBuilder containerEnvironmentBuilder)
    {
        Guid correlationId = Guid.NewGuid();
        _correlationIdCollector.AddCorrelationId(correlationId);

        throw new NotImplementedException();
        //var result = await containerEnvironmentBuilder
        //    .WithEksterneDataEventPublisher(this, correlationId)
        //    .Execute();

        /*//        await Container.StartAsync();
//        long exitCode = await Container.GetExitCodeAsync();
//        var logs = await Container.GetLogsAsync();
//        await Container.StopAsync();
//        await Container.DisposeAsync();

//        return new ContainerExecutionResult(exitCode, logs.Stdout);*/

        //ReturnCode returnCode = (ReturnCode)result.ExitCode;

        //if (returnCode != ReturnCode.Success)
        //{
        //    throw new BatchJobFailedException(result.Stdout);
        //}

        //return returnCode;
    }
}