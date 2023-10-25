using Star.Borgerkommunikation.DomainModel.CodeLists.Static;
using Star.VisiteringOgStatus.CodeLists;

namespace Star.CrossDomainTest.Infrastructure
{
    public class DataCatalog
    {
        // TODO:
        // Below code-chunks contains a lot of redundant code.
        // When the data catalog is more mature is makes sense to look for refactor patterns

        public TestPersonBuilder GetDagpengeModtager(IContainerEnvironmentBuilder builder, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(builder)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Dennis", null, "Dagpengemodtager")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
                .InBorgerkommunikation(x => x.WithBorgerstamdata(PersonCivilRegistrationStatusTypeCodeList.RegistreretMedBopaelIDanskFolkeregister));
        }

        public TestPersonBuilder GetKontanthjaelpsmodtager(IContainerEnvironmentBuilder builder, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(builder)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Kenneth", null, "Kontanthjælpsmodtager")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null);
        }

        public TestPersonBuilder GetFleksJobAnsat(IContainerEnvironmentBuilder builder, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(builder)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Frederik", null, "Fleksjobansat")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Fleksjobansat, DateTime.Today.AddDays(-30), null);
        }

        public TestPersonBuilder GetUddannelseshjælpModtager(IContainerEnvironmentBuilder builder, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(builder)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Ulla", null, "UDdannelseshjælp")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.ModtagerAfUddannelseshjaelp, DateTime.Today.AddDays(-30), null);
        }

        public TestPersonBuilder GetDagpengemodtagerTilmeldt(IContainerEnvironmentBuilder builder, string jobCenter = "10100", string municipality = "101") 
        {
            return TestPersonBuilder.Create(builder)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Torben", "Dagpengemodtager", "Tilmeldt")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("17");
        }

        public TestPersonBuilder GetJobParatKontakthjaelpsmodtager(IContainerEnvironmentBuilder builder, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(builder)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Jesper", null, "Jobparat")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime.Today.AddDays(-30), null)
                .WithPersonCategory(PersonCategoryTypeCodeList.Jobparat);
        }
    }
}
