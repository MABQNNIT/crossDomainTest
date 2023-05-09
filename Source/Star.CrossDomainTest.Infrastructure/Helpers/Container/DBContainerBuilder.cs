using DotNet.Testcontainers.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Star.CrossDomainTest.Infrastructure.Helpers.Container
{
    public class DBContainerBuilder : ContainerBuilder
    {
        private string _databaseName;
        public new DBContainerBuilder WithDatabaseName(string databaseName)
        {
            _databaseName = databaseName;
            return this;
        }
        public override IDBContainer Build()
        {
            var container = base.Build() as IDBContainer;
            container.DatabaseName = _databaseName;
            return container;
        }
    }
}
