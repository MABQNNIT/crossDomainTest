using FluentMigrator;
using Star.Foundation.Migrations.Framework;

namespace Star.CrossDomainTest.Migrations.Migrations._2025_4
{
    [Migration(202509180000)]
    public class AddCrossDomainTestSchema : StarMigrationBase
    {
        public override void Up()
        {
            const string schemaName = "xdt";
            Create.Schema(schemaName);
        }
    }
}