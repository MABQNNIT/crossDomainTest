using FluentMigrator;
using Star.Foundation.Migrations.Framework;

namespace Star.CrossDomainTest.Migrations.Migrations._2025_4
{
    [Migration(202509180001)]
    public class AddInitialTablesForCrossDomainTest : StarMigrationBase
    {
        public override void Up()
        {
            const string schemaName = "xdt";

            Create.Table("SyntheticPerson").WithDescription("Indeholder genererede borgere fra CrossDomainTest og TestDataBuilder").InSchema(schemaName)
                .WithColumnId()
                .WithColumn("CivilRegistrationIdentifier").AsString(10).NotNullable().WithColumnDescription("Borgers CPR")
                .WithColumn("Instructions").AsString(int.MaxValue).NotNullable().WithColumnDescription("Instruktioner")
                .WithColumn("ExpiryDateTime").AsDateTime2().Nullable().WithColumnDescription("Udløbsdato hvor borger skal slettes igen")
                .WithAuditableDataModel(allowColumnsCreatedAndUpdatedToBeNull: false);
        }
    }
}