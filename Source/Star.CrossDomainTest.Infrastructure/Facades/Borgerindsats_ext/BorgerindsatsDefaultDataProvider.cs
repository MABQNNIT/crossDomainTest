using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Aktivitet;
using Star.Borgerindsats.ClientApi.V2.Plan;

namespace Star.CrossDomainTest.Infrastructure.Facades.Borgerindsats_ext
{
    internal class BorgerindsatsDefaultDataProvider : IBorgerindsatsDefaultDataProvider
    {
        public AktivitetV1Facade.CreateAktivitetRequestDtoWrapper GetDefaultDataForCreateAktivitetInAktivitetV1Facade()
        {
            AktivitetV1Facade.CreateAktivitetRequestDtoWrapper wrapper = new AktivitetV1Facade.CreateAktivitetRequestDtoWrapper();

            AdresseDto adresseDto = new AdresseDto("København N", "3", "38", "DA", "2200", null, "Vermundsgade");
            AktivitetsudbyderDto aktivitetsudbyderDto = new AktivitetsudbyderDto("12345678", "1234567890");
            Star.Borgerindsats.ClientApi.V1.Aktivitet.MyndighedDto myndighedDto = new Star.Borgerindsats.ClientApi.V1.Aktivitet.MyndighedDto("17", OrganisationTypeCodeList.AKasse);
            Star.Borgerindsats.ClientApi.V1.Aktivitet.SagsbehandlerDto sagsbehandlerDto = new Star.Borgerindsats.ClientApi.V1.Aktivitet.SagsbehandlerDto("Gary", "mgs@dunder-mifflin.com", "Michael", "Gary", "12345678", null);
            Star.Borgerindsats.ClientApi.V1.Aktivitet.AnsvarligMyndighedDto ansvarligMyndighedDto = new Star.Borgerindsats.ClientApi.V1.Aktivitet.AnsvarligMyndighedDto(myndighedDto, sagsbehandlerDto);
            EksternReferenceDto eksternReferenceDto1 = new EksternReferenceDto("Opslået på Jobnet", "1", EksternReferenceTypeCodeList.Jobannonce, ClientSystemTypeCodeList.Jobnet);
            EksternReferenceDto eksternReferenceDto2 = new EksternReferenceDto("Intern opgave hos CBrain", "2", EksternReferenceTypeCodeList.Jobannonce, ClientSystemTypeCodeList.CBrain);
            ICollection<EksternReferenceDto> eksternReferenceDtos = new List<EksternReferenceDto>() { eksternReferenceDto1, eksternReferenceDto2 };
            KontaktpersonDto kontaktpersonDto = new KontaktpersonDto("Kurt", "dwight@shrute-farms.com", "Dwight", "Kurt", "72217400");
            AktivitetStamdataDto aktivitetStamdata = new AktivitetStamdataDto(Guid.NewGuid(),
                adresseDto,
                "Skal lære at møde til tiden",
                "Kontrol af mødedisciplin",
                AktivitetsStatusTypeCodeList.Aftalt,
                AktivitetsStatusAarsagsTypeCodeList.UdeblevetFraStartEllerMoede,
                "STAR",
                aktivitetsudbyderDto,
                ansvarligMyndighedDto,
                eksternReferenceDtos,
                DateTime.Now,
                false,
                kontaktpersonDto,
                15,
                Guid.NewGuid(),
                DateTime.Now.AddDays(14),
                DateTime.Now.AddDays(7),
                30,
                "Mødte ikke til den aftalte tid");

            VirksomhedsrettetAktivitetDto virksomhedsrettetAktivitetDto = new VirksomhedsrettetAktivitetDto(
                AktiveringspuljeTypeCodeList.VoksenlaerlingBeskaeftigelseUfaglaert,
                Guid.NewGuid(),
                "http://data.star.dk/esco/occupation/ef5618fa-2731-494f-90e4-eada7cf68541",
                FleksJobansaettelseTypeCodeList.FleksjobansattePaaNyOrdningIMidlertidigFleksjob,
                FormaalskodeTypeCodeList.Arbejdsfastholdelse,
                "Super good job",
                1,
                JobtilbudTypeCodeList.FleksjobForPersonerMedNedsatErhvervsevne,
                //JobtilbudTypeCodeList.Voksenelev,
                MyndighedsomraadeTypeCodeList.Privat,
                true,
                TimetilskudsatsTypeCodeList.Voksenelev98GStk12Pkt
                );

            AktivitetDto aktivitetDto = new AktivitetDto(
                aktivitetStamdata,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                virksomhedsrettetAktivitetDto);

            wrapper.Aktivitet = aktivitetDto;
            return wrapper;
        }

        public IntegrationslovV1Facade.AfslutKontraktRequestDtoWrapper GetDefaultDataForAfslutKontraktInIntegrationslovV1Facade()
        {
            throw new NotImplementedException();
        }

        public IntegrationslovV1Facade.CreateIntegrationslovsdataRequestDtoWrapper GetDefaultDataForCreateIntegrationslovsdataInIntegrationslovV1Facade()
        {
            throw new NotImplementedException();
        }

        public KravTilJobsoegningV1Facade.CreateKravTilJobsoegningRequestDtoWrapper GetDefaultDataForCreateKravTilJobsoegningInKravTilJobsoegningV1Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV1Facade.CreatePlanRequestDtoWrapper GetDefaultDataForCreatePlanInPlanV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.UpdateRehabiliteringsforloebRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsforloebInRehabiliteringsforloebV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsindstillingV1Facade.CreateRehabiliteringsindstillingDtoWrapper GetDefaultDataForCreateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsindstillingV1Facade.UpdateRehabiliteringsindstillingRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade()
        {
            throw new NotImplementedException();
        }

        public AktivitetV1Facade.UpdateAktivitetRequestDtoWrapper GetDefaultDataForUpdateAktivitetInAktivitetV1Facade()
        {
            throw new NotImplementedException();
        }

        public AsylovergivelseV1Facade.CreateAsylovergivelseRequestDtoWrapper GetDefaultDataForCreateAsylovergivelseInAsylovergivelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public AsylovergivelseV1Facade.UpdateAsylovergivelseRequestDtoWrapper GetDefaultDataForUpdateAsylovergivelseInAsylovergivelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV2Facade.CreatePlanRequestDtoWrapper GetDefaultDataForCreatePlanInPlanV2Facade()
        {
            PlanV2Facade.CreatePlanRequestDtoWrapper wrapper = new PlanV2Facade.CreatePlanRequestDtoWrapper();
            Star.Borgerindsats.ClientApi.V2.Plan.MyndighedDto myndighed = new Star.Borgerindsats.ClientApi.V2.Plan.MyndighedDto("101", OrganisationTypeCodeList.AKasse);
            Star.Borgerindsats.ClientApi.V2.Plan.SagsbehandlerDto sagsbehandler = new Star.Borgerindsats.ClientApi.V2.Plan.SagsbehandlerDto("mock", "mock@gmail.com", "mock", "mock", "00000000", "11223344");
            Star.Borgerindsats.ClientApi.V2.Plan.AnsvarligMyndighedDto ansvarligMyndighed = new Star.Borgerindsats.ClientApi.V2.Plan.AnsvarligMyndighedDto(myndighed, sagsbehandler);
            CreateMaalDto maal = new CreateMaalDto(Guid.NewGuid(), "målbeskrivelse", null, "målkode", MaalKodeTypeCodeList.Disco, 1);
            CreatePlanmaalDto planmaal = new CreatePlanmaalDto(ansvarligMyndighed, new List<CreateMaalDto> { maal }, DateTime.Now, "mock");
            wrapper.PlanType = PlanTypeCodeList.Jobplan;
            wrapper.Planmaal = planmaal;
            return wrapper;
        }

        public PlanV2Facade.UpdateMaalbeskrivelseRequestDtoWrapper GetDefaultDataForUpdateMaalbeskrivelseInPlanV2Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV2Facade.UpdatePlanbeskrivelseRequestDtoWrapper GetDefaultDataForUpdatePlanbeskrivelseInPlanV2Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.CreateRehabiliteringsdokumentRequestDtoWrapper GetDefaultDataForCreateRehabiliteringsdokumentInRehabiliteringsforloebV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.UpdateRehabiliteringsdokumentRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsdokumentInRehabiliteringsforloebV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
