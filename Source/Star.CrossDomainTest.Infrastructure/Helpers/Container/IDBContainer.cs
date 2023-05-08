using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using Microsoft.Extensions.Logging;
using Star.CrossDomainTest.Infrastructure.Helpers.Container;
using Star.Foundation.Framework.Cqs.BatchJob;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
namespace Star.CrossDomainTest.Infrastructure.Helpers.Container;

public interface IDBContainer : IContainer
{
    string DatabaseName { get; set; }
}

public class DBContainerBuilder : ContainerBuilder
{
    private string _databaseName;
    public DBContainerBuilder WithDatabaseName(string databaseName)
    {
        _databaseName = databaseName;
        return this;
    }
    public new IDBContainer Build()
    {
        var container = base.Build() as IDBContainer;
        container.DatabaseName = _databaseName;
        return container;
    }
}