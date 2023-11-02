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
                .WithPersonName("Dennis", null, "Dagpenge")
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
                .WithPersonName("Konnie", null, "Kontanthjælp")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null);
        }

        public TestPersonBuilder GetFleksJobAnsat(IContainerEnvironment environment, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(environment)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Flemming", null, "Fleksjob")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Fleksjobansat, DateTime.Today.AddDays(-30), null);
        }

        public TestPersonBuilder GetUddannelseshjælpModtager(IContainerEnvironment environment, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(environment)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Ulla", null, "Uddannelseshjælp")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.ModtagerAfUddannelseshjaelp, DateTime.Today.AddDays(-30), null)
                .WithPersonCategory(PersonCategoryTypeCodeList.Aktivitetsparat);
        }

        public TestPersonBuilder GetJobParatKontakthjaelpsmodtager(IContainerEnvironment environment, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(environment)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Jesper", null, "Jobparat")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Kontanthjaelpsmodtager, DateTime.Today.AddDays(-30), null)
                .WithPersonCategory(PersonCategoryTypeCodeList.Jobparat);
        }

        public TestPersonBuilder GetUdenYdelse(IContainerEnvironment environment, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(environment)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Ulrik", null, "UdenYdelse")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.UdenYdelse, DateTime.Today.AddDays(-30), null);
        }

        public TestPersonBuilder GetRevalidering(IContainerEnvironment environment, string jobCenter = "10100", string municipality = "101")
        {
            return TestPersonBuilder.Create(environment)
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName("Rene", null, "Revalidering")
                .WithPersonAddress()
                .WithContactGroup(ContactGroupTypeCodeList.Revalidering, DateTime.Today.AddDays(-30), null)
                .WithUnemploymentFund("14");
        }
    }
}
