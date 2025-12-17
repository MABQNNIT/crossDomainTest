using Star.VisiteringOgStatus.CodeLists;

namespace Star.CrossDomainTest.Common
{
    public class DataCatalog
    {
        public ICrossDomainTestPersonBuilder GetDagpengeModtager(ICrossDomainTestPersonBuilder? builder = null, string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Dennis", "Dagpenge", ContactGroupTypeCodeList.Dagpengemodtager, jobCenter, municipality, builder)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null);
        }

        public ICrossDomainTestPersonBuilder GetTilmeldtDagpengemodtager(ICrossDomainTestPersonBuilder? builder = null, string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Dennis", "Dagpenge", ContactGroupTypeCodeList.Dagpengemodtager, jobCenter, municipality, builder)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
                .InVisiteringOgStatus(x => x.WithEnrollment(ClientCategoryTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(100), null, CurrentUnemploymentStatusTypeCodeList.Ledig));
        }

        public ICrossDomainTestPersonBuilder GetTilmeldtDagpengemodtagerWithBooking(ICrossDomainTestPersonBuilder? builder = null, string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Dennis", "Dagpenge", ContactGroupTypeCodeList.Dagpengemodtager, jobCenter, municipality, builder)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
                .InVisiteringOgStatus(x => x.WithEnrollment(ClientCategoryTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(100), null, CurrentUnemploymentStatusTypeCodeList.Ledig))
                .InKontaktforloeb(x => x.WithDefaultIndkaldelse());
        }

        public ICrossDomainTestPersonBuilder GetBorgerUdenFritagelser(ICrossDomainTestPersonBuilder? builder = null, string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Dennis", "Dagpenge", ContactGroupTypeCodeList.Dagpengemodtager, jobCenter, municipality, builder)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
                .InVisiteringOgStatus(x => x.WithEnrollment(ClientCategoryTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(100), null, CurrentUnemploymentStatusTypeCodeList.Ledig));
        }

        public ICrossDomainTestPersonBuilder GetDagpengemodtagerWithSorgorlov(ICrossDomainTestPersonBuilder? builder = null, string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Dennis", "Dagpenge", ContactGroupTypeCodeList.Dagpengemodtager, jobCenter, municipality, builder)
                .WithUnemploymentFund("15", DateTime.Now.AddDays(-10), null)
                .InVisiteringOgStatus(x => x.WithEnrollment(ClientCategoryTypeCodeList.Dagpengemodtager, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(100), null, CurrentUnemploymentStatusTypeCodeList.Ledig))
                .InVisiteringOgStatus(x => x.WithAbsence(AbsenceTypeCodeList.Sorgorlov, DateTime.Today, DateTime.Today.AddDays(30), null, null, true, false));
        }

        public ICrossDomainTestPersonBuilder GetKontanthjaelpsmodtager(string jobCenter = "20100", string municipality = "201")
        {
            return CreateDefaultPersonaBuilder("Konnie", "Kontanthjælp", ContactGroupTypeCodeList.Kontanthjaelpsmodtager, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetKontanthjaelpsmodtagerIkkeVisiteret(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Konnie", "Kontanthjælp", ContactGroupTypeCodeList.Kontanthjaelpsmodtager, jobCenter, municipality)
                .WithPersonCategory(PersonCategoryTypeCodeList.IkkeVisiteret);
        }

        public ICrossDomainTestPersonBuilder GetKontanthjaelpsModtagerAktivitetsparat(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Karl", "Kontanthjælp", ContactGroupTypeCodeList.Kontanthjaelpsmodtager, jobCenter, municipality)
                .WithPersonCategory(PersonCategoryTypeCodeList.Aktivitetsparat);
        }

        public ICrossDomainTestPersonBuilder GetSygedagpengemodtagerFraLedighed(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Sanne", "Sygedagpengemodtager", ContactGroupTypeCodeList.SygedagpengemodtagerFraLedighed, jobCenter, municipality)
                .InVisiteringOgStatus(x => x.WithAbsence(DateTime.Today.AddDays(-30), DateTime.Today.AddDays(10), Guid.NewGuid(), AbsenceTypeCodeList.SygdomSygemelding));
            //TODO: Der mangler NemRefusionIdentifier - dette findes ikke i builderen endnu
        }

        public ICrossDomainTestPersonBuilder GetSygedagpengemodtagerFraBeskaeftigelse(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Søren", "Sygedagpengemodtager", ContactGroupTypeCodeList.SygedagpengemodtagerFraBeskaeftigelse, jobCenter, municipality)
                .InVisiteringOgStatus(x => x.WithAbsence(DateTime.Today.AddDays(-30), DateTime.Today.AddDays(10), null, AbsenceTypeCodeList.SygdomSygemelding));
            //TODO: Der mangler NemRefusionIdentifier - dette findes ikke i builderen endnu
        }

        public ICrossDomainTestPersonBuilder GetRehabilitent(string jobCenter = "10100", string municipality = "101")
        {
            //TODO: Denne persona kan først defineres, når Rehabiliteringsplan er implementeret i personbuilder i Borgerindsats
            throw new NotImplementedException();
        }

        public ICrossDomainTestPersonBuilder GetIntegrationsKontrakt(string jobCenter = "10100", string municipality = "101")
        {
            //TODO: Denne persona kan først defineres, når Integrationskontrakt er implementeret i personbuilder i Borgerindsats
            throw new NotImplementedException();
        }

        public ICrossDomainTestPersonBuilder GetDagpengemodtagerMedForsoeg(string jobCenter = "10100", string municipality = "101")
        {
            //TODO: Hvilken Guid skal anvendes i WithAbsence
            return CreateDefaultPersonaBuilder("Dina", "DagpengemodtagerMedForsoeg", ContactGroupTypeCodeList.Dagpengemodtager, jobCenter, municipality)
                .WithUnemploymentFund()
                .InVisiteringOgStatus(x => x.WithAbsence(DateTime.Today.AddDays(-30), DateTime.Today.AddDays(30), Guid.NewGuid(), AbsenceTypeCodeList.KontaktforloebErHosAKassen));
        }

        public ICrossDomainTestPersonBuilder GetSelvforsoergende(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Selma", "Selvforsørger", ContactGroupTypeCodeList.SelvforsoergedeUdlaendingeOmfattetAfSelvforsoergelsesHjemsendelsesEllerIntegrationsprogrammet, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetIndvandrereOmfattetAfIntroduktionsforloebet(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Ida", "Introduktionsforløb", ContactGroupTypeCodeList.IndvandrereOmfattetAfIntroduktionsforloebet, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetBeskaeftigede(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Brian", "Beskæftiget", ContactGroupTypeCodeList.Beskaeftigede, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetHjemrejseydelsesmodtager(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Henning", "Hjemrejseydelsesmodtager", ContactGroupTypeCodeList.IntegrationsydelsesmodtagerOmfattetAfSelvforsoergelsesHjemsendelsesEllerIntegrationsprogrammet, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetFleksJobAnsat(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Flemming", "Fleksjobansat", ContactGroupTypeCodeList.Fleksjobansat, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetFleksJobVisiteret(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Freja", "Fleksjobvisiteret", ContactGroupTypeCodeList.Fleksjobvisiteret, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetUddannelseshjaelpModtager(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Ulla", "Uddannelseshjælp", ContactGroupTypeCodeList.ModtagerAfUddannelseshjaelp, jobCenter, municipality)
                .WithPersonCategory(PersonCategoryTypeCodeList.Aktivitetsparat);
        }

        public ICrossDomainTestPersonBuilder GetJobParatKontakthjaelpsmodtager(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Jesper", "Jobparat", ContactGroupTypeCodeList.Kontanthjaelpsmodtager, jobCenter, municipality)
                .WithPersonCategory(PersonCategoryTypeCodeList.Jobparat);
        }

        public ICrossDomainTestPersonBuilder GetUdenYdelse(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Ulrik", "UdenYdelse", ContactGroupTypeCodeList.UdenYdelse, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetRevalidering(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Rene", "Revalidering", ContactGroupTypeCodeList.Revalidering, jobCenter, municipality)
                .WithUnemploymentFund("14"); // TODO: Skal denne være med?
        }

        public ICrossDomainTestPersonBuilder GetForRevalidering(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Freddy", "ForRevalidering", ContactGroupTypeCodeList.ForRevalidering, jobCenter, municipality);
        }

        public ICrossDomainTestPersonBuilder GetOvergangsydelsesmodtager(string jobCenter = "10100", string municipality = "101")
        {
            return CreateDefaultPersonaBuilder("Ole", "Overgangsydelsesmodtager", ContactGroupTypeCodeList.OvergangsydelsesmodtagerOmfattetAfIntroduktionsprogramEfterINL, jobCenter, municipality);
        }

        private ICrossDomainTestPersonBuilder CreateDefaultPersonaBuilder(string firstName, string lastName, ContactGroupTypeCodeList contactGroup, string jobCenter = "10100", string municipality = "101", ICrossDomainTestPersonBuilder? builder = null)
        {
            return CreateBuilder()
                .WithJobCenter(jobCenter)
                .WithMunicipality(municipality)
                .WithPersonName(firstName, null, lastName)
                .WithPersonAddress()
                .WithContactGroup(contactGroup, DateTime.Today.AddDays(-30), null);
        }

        protected virtual ICrossDomainTestPersonBuilder CreateBuilder() => CrossDomainTestPersonBuilder.Create();
    }
}
