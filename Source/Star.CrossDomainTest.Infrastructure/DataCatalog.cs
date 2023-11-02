using Star.Borgerkommunikation.DomainModel.CodeLists.Static;
using Star.VisiteringOgStatus.CodeLists;

namespace Star.CrossDomainTest.Infrastructure
{
    public class DataCatalog
    {
        // TODO:
        // Below code-chunks contains a lot of redundant code.
        // When the data catalog is more mature is makes sense to look for refactor patterns

        public TestPersonBuilder GetDagpengeModtager(IContainerEnvironment environment, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(environment)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName()
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
                .InBorgerkommunikation(x => x.WithBorgerstamdata(PersonCivilRegistrationStatusTypeCodeList.RegistreretMedBopaelIDanskFolkeregister));
        }

        public TestPersonBuilder GetKontanthjaelpsmodtager(IContainerEnvironment environment, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(environment)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName()
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null);
        }
    }
}
