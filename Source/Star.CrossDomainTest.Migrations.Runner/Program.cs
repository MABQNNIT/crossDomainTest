using Star.CrossDomainTest.Migrations.Migrations._2025_4;
using Star.Foundation.Migrations.Runner;

namespace Star.CrossDomainTest.Migrations.Runner
{
    internal class Program
    {
        static int Main(string[] args)
        {
            return new StarMigrationRunner().Run(migrationAssembly: typeof(AddInitialTablesForCrossDomainTest).Assembly);
        }
    }
}
