using Star.Borgerindsats.ClientApi.Shared;
using Star.Borgerindsats.ClientApi.V1.Aktivitet;
using Star.Borgerindsats.ClientApi.V1.Integrationslov;
using Star.Borgerindsats.ClientApi.V1.KravTilJobsoegning;
using Star.Borgerindsats.ClientApi.V2.Plan;
using Star.Borgerindsats.CrossDomainTest;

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
            AktivitetStamdataDto aktivitetStamdata = new AktivitetStamdataDto(null,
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
                null,
                DateTime.Now.AddDays(14),
                DateTime.Now.AddDays(7),
                30,
                "Mødte ikke til den aftalte tid");

            VirksomhedsrettetAktivitetDto virksomhedsrettetAktivitetDto = new VirksomhedsrettetAktivitetDto(
                AktiveringspuljeTypeCodeList.VoksenlaerlingBeskaeftigelseUfaglaert,
                EscoStarCodes.Default.AliasIdentifier,
                EscoStarCodes.Default.ConceptUriDa,
                FleksJobansaettelseTypeCodeList.FleksjobansattePaaNyOrdningIMidlertidigFleksjob,
                FormaalskodeTypeCodeList.Arbejdsfastholdelse,
                "Super good job",
                1,
                JobtilbudTypeCodeList.Voksenelev,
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
                virksomhedsrettetAktivitetDto);

            wrapper.Aktivitet = aktivitetDto;
            return wrapper;
        }

        public IntegrationslovV1Facade.AfslutKontraktRequestDtoWrapper GetDefaultDataForAfslutKontraktInIntegrationslovV1Facade()
        {
            IntegrationslovV1Facade.AfslutKontraktRequestDtoWrapper wrapper = new IntegrationslovV1Facade.AfslutKontraktRequestDtoWrapper();
            AfslutKontraktRequestDto finishInterviewDto = new AfslutKontraktRequestDto("afsluttende kommentar", DateTime.Today);
            wrapper.Kommentar = finishInterviewDto.Kommentar;
            wrapper.KontraktSlutdato = finishInterviewDto.KontraktSlutdato;
            return wrapper;
        }

        public IntegrationslovV1Facade.CreateIntegrationslovsdataRequestDtoWrapper GetDefaultDataForCreateIntegrationslovsdataInIntegrationslovV1Facade()
        {
            IntegrationslovV1Facade.CreateIntegrationslovsdataRequestDtoWrapper wrapper = new IntegrationslovV1Facade.CreateIntegrationslovsdataRequestDtoWrapper
            {
                KoordinerendeForvaltning = "koordinerende forvaltning",
                Borgersprog = new List<SprogDto> { new SprogDto(LanguageSkillLevelTypeCodeList.Oevet, LanguageSkillLevelTypeCodeList.Oevet, "meget erfaring", new SprogStamdataDto(5, null), LanguageSkillLevelTypeCodeList.Oevet, LanguageSkillLevelTypeCodeList.Oevet) },
                Kommentar = "han er en god mand og vil rigtig gerne blive en del af vores samfund",
                Helbredstilstand = new CreateHelbredstilstandDto("Han er døende", "skal til lægen"),
                Helbredsvurdering = new CreateHelbredsvurderingDto(true, "han har 2 dage tilbage at leve i", true, "han klarer den ikke"),
                Kontraktvarighed = new KontraktvarighedDto(DateTime.Today, DateTime.Today.AddDays(1), DateTime.Today.AddDays(1), DateTime.Today),
                Uddannelse = new CreateUddannelseDto(DateTime.Today, UddannelsesVurderingssagsstatusTypeCodeList.SagErPaabegyndt),
                IntegrationslovsdataIdentifier = null,
                Kontrakt = new CreateKontraktDto(1, new CreateDanskmaalDto(DanskmaalTypeCodeList.Danskuddannelse1, DateTime.Now, DateTime.Now), null, "Dårligt", "endnu dårligere", AarsagTilOpholdstilladelseTypeCodeList.FamiliesammenfoertUdlaending),
            };
            return wrapper;
        }

        public KravTilJobsoegningV1Facade.CreateKravTilJobsoegningRequestDtoWrapper GetDefaultDataForCreateKravTilJobsoegningInKravTilJobsoegningV1Facade()
        {
            KravTilJobsoegningV1Facade.CreateKravTilJobsoegningRequestDtoWrapper wrapper = new KravTilJobsoegningV1Facade.CreateKravTilJobsoegningRequestDtoWrapper
            {
                GeografiskOmraader = new List<CreateGeografiskOmraadeDto> { new CreateGeografiskOmraadeDto(AnsoegningsomraadeTypeCodeList.Nordjylland, "i en sump", GeografiskOmraadeTypeCodeList.Fritekst, new CreateKommuneomraadeDto("sumpe kommune", new List<string> { "101" })) },
                SkalSoegeSom = new List<CreateSkalSoegeSomDto> { new CreateSkalSoegeSomDto("Tømmer", new EscoStarStillingerDto(EscoStarCodes.Default.AliasIdentifier, EscoStarCodes.Default.ConceptUriDa), FagomraadeTypeCodeList.EscoStar) },
                AnsvarligMyndighed = new Star.Borgerindsats.ClientApi.V1.KravTilJobsoegning.AnsvarligMyndighedDto(new Star.Borgerindsats.ClientApi.V1.KravTilJobsoegning.MyndighedDto("101", "myndighedsnavn", OrganisationTypeCodeList.AKasse), new Star.Borgerindsats.ClientApi.V1.KravTilJobsoegning.SagsbehandlerDto("testefternavn", "test@email.com", "testfornavn", "testmellemnavn", "testid", "00000000"))
            };
            return wrapper;
        }

        public PlanV1Facade.CreatePlanRequestDtoWrapper GetDefaultDataForCreatePlanInPlanV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.UpdateRehabiliteringsforloebRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsforloebInRehabiliteringsforloebV1Facade()
        {
            return new RehabiliteringsforloebV1Facade.UpdateRehabiliteringsforloebRequestDtoWrapper
            {
                RehabiliteringsforloebStatus = RehabiliteringsforloebStatusCodeList.ForberedendeDel,
                Berigtigelseskommentar = "Forberedende del kommentar",
                IndstillingId = null
            };
        }

        public RehabiliteringsindstillingV1Facade.CreateRehabiliteringsindstillingDtoWrapper GetDefaultDataForCreateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade()
        {
            return new RehabiliteringsindstillingV1Facade.CreateRehabiliteringsindstillingDtoWrapper
            {
                Formaal = "formål beskrivelse",
                Indstillingsdato = DateTime.Today,
                RehabiliteringsindstillingResultatType = RehabiliteringsindstillingResultatTypeCodeList.NytJobafklaringsforloeb,
                VarighedIMaaneder = 2
            };
        }

        public RehabiliteringsindstillingV1Facade.UpdateRehabiliteringsindstillingRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsindstillingInRehabiliteringsindstillingV1Facade()
        {
            return new RehabiliteringsindstillingV1Facade.UpdateRehabiliteringsindstillingRequestDtoWrapper
            {
                Berigtigelseskommentar = "berigtigelseskommentar",
                Formaal = "formål",
                Indstillingsdato = DateTime.Today,
                VarighedIMaaneder = 2,
                RehabiliteringsindstillingResultatType = RehabiliteringsindstillingResultatTypeCodeList.SygedagpengeKategori3
            };
        }

        public AktivitetV1Facade.UpdateAktivitetRequestDtoWrapper GetDefaultDataForUpdateAktivitetInAktivitetV1Facade()
        {
            AktivitetV1Facade.UpdateAktivitetRequestDtoWrapper wrapper = new AktivitetV1Facade.UpdateAktivitetRequestDtoWrapper();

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
                EscoStarCodes.Default.AliasIdentifier,
                EscoStarCodes.Default.ConceptUriDa,
                FleksJobansaettelseTypeCodeList.FleksjobansattePaaNyOrdningIMidlertidigFleksjob,
                FormaalskodeTypeCodeList.Arbejdsfastholdelse,
                "Super good job",
                1,
                JobtilbudTypeCodeList.Voksenelev,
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
                virksomhedsrettetAktivitetDto);

            wrapper.Aktivitet = aktivitetDto;
            return wrapper;
        }

        public AsylovergivelseV1Facade.CreateAsylovergivelseRequestDtoWrapper GetDefaultDataForCreateAsylovergivelseInAsylovergivelseV1Facade()
        {
            return new AsylovergivelseV1Facade.CreateAsylovergivelseRequestDtoWrapper
            {
                Overgivelsesdato = DateTime.Today,
                Overgivelseskommunekode = "101",
                TidligCvOvergivelsesdato = DateTime.Today,
                TidligKontraktOvergivelsesdato = DateTime.Today
            };
        }

        public AsylovergivelseV1Facade.UpdateAsylovergivelseRequestDtoWrapper GetDefaultDataForUpdateAsylovergivelseInAsylovergivelseV1Facade()
        {
            return new AsylovergivelseV1Facade.UpdateAsylovergivelseRequestDtoWrapper
            {
                Overgivelsesdato = DateTime.Today,
                Overgivelseskommunekode = "101",
                TidligCvOvergivelsesdato = DateTime.Today,
                TidligKontraktOvergivelsesdato = DateTime.Today,
                Kommentar = "kommentar"
            };
        }

        public PlanV2Facade.CreatePlanRequestDtoWrapper GetDefaultDataForCreatePlanInPlanV2Facade()
        {
            PlanV2Facade.CreatePlanRequestDtoWrapper wrapper = new PlanV2Facade.CreatePlanRequestDtoWrapper();
            Star.Borgerindsats.ClientApi.V2.Plan.MyndighedDto myndighed = new Star.Borgerindsats.ClientApi.V2.Plan.MyndighedDto("10100", OrganisationTypeCodeList.JobCenter);
            Star.Borgerindsats.ClientApi.V2.Plan.SagsbehandlerDto sagsbehandler = new Star.Borgerindsats.ClientApi.V2.Plan.SagsbehandlerDto("mock", "mock@gmail.com", "mock", "mock", "00000000", "11223344");
            Star.Borgerindsats.ClientApi.V2.Plan.AnsvarligMyndighedDto ansvarligMyndighed = new Star.Borgerindsats.ClientApi.V2.Plan.AnsvarligMyndighedDto(myndighed, sagsbehandler);
            CreateMaalDto maal = new CreateMaalDto(EscoStarCodes.Default.AliasIdentifier, "målbeskrivelse", null, EscoStarCodes.Default.ConceptUriDa, MaalKodeTypeCodeList.EscoStar, 1);
            CreatePlanmaalDto planmaal = new CreatePlanmaalDto(ansvarligMyndighed, new List<CreateMaalDto> { maal }, DateTime.Now, null);
            wrapper.PlanType = PlanTypeCodeList.Jobplan;
            wrapper.Planmaal = planmaal;
            return wrapper;
        }

        public PlanV2Facade.UpdateMaalbeskrivelseRequestDtoWrapper GetDefaultDataForUpdateMaalbeskrivelseInPlanV2Facade()
        {
            return new PlanV2Facade.UpdateMaalbeskrivelseRequestDtoWrapper
            {
                Maalbeskrivelse = "maal beskrivelse"
            };
        }

        public PlanV2Facade.UpdatePlanbeskrivelseRequestDtoWrapper GetDefaultDataForUpdatePlanbeskrivelseInPlanV2Facade()
        {
            return new PlanV2Facade.UpdatePlanbeskrivelseRequestDtoWrapper
            {
                PlanBeskrivelse = "plan beskrivelse"
            };
        }

        public RehabiliteringsforloebV1Facade.CreateRehabiliteringsdokumentRequestDtoWrapper GetDefaultDataForCreateRehabiliteringsdokumentInRehabiliteringsforloebV1Facade()
        {
            var bytes = new Byte[10];
            new Random().NextBytes(bytes);
            return new RehabiliteringsforloebV1Facade.CreateRehabiliteringsdokumentRequestDtoWrapper
            {
                Dokumentdata =bytes,
                DokumentExtensionType = DokumentTypeCodeList.Pdf,
                RehabiliteringsdokumentType = RehabiliteringsdokumentTypeCodeList.BilagTilForberendeDokument,
                Titel = "titel"
            };
        }

        public RehabiliteringsforloebV1Facade.UpdateRehabiliteringsdokumentRequestDtoWrapper GetDefaultDataForUpdateRehabiliteringsdokumentInRehabiliteringsforloebV1Facade()
        {
            var bytes = new Byte[10];
            new Random().NextBytes(bytes);
            return new RehabiliteringsforloebV1Facade.UpdateRehabiliteringsdokumentRequestDtoWrapper
            {
                Dokumentdata = bytes,
                DokumentExtensionType = DokumentTypeCodeList.Pdf,
                RehabiliteringsdokumentType = RehabiliteringsdokumentTypeCodeList.BilagTilForberendeDokument,
                Titel = "titel",
                Berigtigelseskommentar = "berigtigelseskommentar"
            };
        }

        public IntegrationslovV1Facade.AfslutKontraktRequestDtoWrapper GetDefaultDataForAfslutSenesteKontraktInIntegrationslovV1Facade()
        {
            return new IntegrationslovV1Facade.AfslutKontraktRequestDtoWrapper
            {
                Kommentar = "afslutkontraktkommentar",
                KontraktSlutdato = DateTime.Today
            };
        }

        public PlanV2Facade.CreatePlanRequestDtoWrapper GetDefaultDataForCreatePlanMedIdInPlanV2Facade()
        {
            Star.Borgerindsats.ClientApi.V2.Plan.MyndighedDto myndighed = new Star.Borgerindsats.ClientApi.V2.Plan.MyndighedDto("101", OrganisationTypeCodeList.AKasse);
            Star.Borgerindsats.ClientApi.V2.Plan.SagsbehandlerDto sagsbehandler = new Star.Borgerindsats.ClientApi.V2.Plan.SagsbehandlerDto("mock", "mock@gmail.com", "mock", "mock", "00000000", "11223344");
            Star.Borgerindsats.ClientApi.V2.Plan.AnsvarligMyndighedDto ansvarligMyndighed = new Star.Borgerindsats.ClientApi.V2.Plan.AnsvarligMyndighedDto(myndighed, sagsbehandler);
            var maal = new CreateMaalDto(EscoStarCodes.Default.AliasIdentifier, "målbeskrivelse", null, EscoStarCodes.Default.ConceptUriDa, MaalKodeTypeCodeList.Disco, 1);

            return new PlanV2Facade.CreatePlanRequestDtoWrapper
            {
                Planmaal = new CreatePlanmaalDto(ansvarligMyndighed, new List<CreateMaalDto> { maal }, DateTime.Now, "mock"),
                PlanType = PlanTypeCodeList.Jobplan,
                UddannelsesPlan = new UddannelsesplanDto(null, false, "kommentar", null, UddannelsesplanTrinTypeCodeList.Trin1, null, null)
            };
        }

        public RehabiliteringsforloebV1Facade.CreateRehabiliteringsdokumentRequestDtoWrapper GetDefaultDataForCreateRehabiliteringsdokumentMedIdInRehabiliteringsforloebV1Facade()
        {
            var bytes = new Byte[10];
            new Random().NextBytes(bytes);
            return new RehabiliteringsforloebV1Facade.CreateRehabiliteringsdokumentRequestDtoWrapper
            {
                Dokumentdata = bytes,
                DokumentExtensionType = DokumentTypeCodeList.Pdf,
                RehabiliteringsdokumentType = RehabiliteringsdokumentTypeCodeList.Indstillingsdokument,
                Titel = "titel"
            };
        }

        public RehabiliteringsindstillingV1Facade.CreateRehabiliteringsindstillingDtoWrapper GetDefaultDataForCreateRehabiliteringsindstillingMedIdInRehabiliteringsindstillingV1Facade()
        {
            return new RehabiliteringsindstillingV1Facade.CreateRehabiliteringsindstillingDtoWrapper
            {
                Formaal = "formål",
                Indstillingsdato = DateTime.Today,
                RehabiliteringsindstillingResultatType = RehabiliteringsindstillingResultatTypeCodeList.Ressourceforloeb,
                VarighedIMaaneder = 3
            };
        }

        public AktivitetV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInAktivitetV1Facade()
        {
            throw new NotImplementedException();
        }

        public AktivitetV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInAktivitetV1Facade()
        {
            throw new NotImplementedException();
        }

        public AsylovergivelseV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInAsylovergivelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public AsylovergivelseV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInAsylovergivelseV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerindsatsStatusV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInBorgerindsatsStatusV1Facade()
        {
            throw new NotImplementedException();
        }

        public BorgerindsatsStatusV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInBorgerindsatsStatusV1Facade()
        {
            throw new NotImplementedException();
        }

        public Borgerindsats.CodeListsV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInCodeListsV1Facade()
        {
            throw new NotImplementedException();
        }

        public Borgerindsats.CodeListsV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInCodeListsV1Facade()
        {
            throw new NotImplementedException();
        }

        public IntegrationslovV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInIntegrationslovV1Facade()
        {
            throw new NotImplementedException();
        }

        public IntegrationslovV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInIntegrationslovV1Facade()
        {
            throw new NotImplementedException();
        }

        public KravTilJobsoegningV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInKravTilJobsoegningV1Facade()
        {
            throw new NotImplementedException();
        }

        public KravTilJobsoegningV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInKravTilJobsoegningV1Facade()
        {
            throw new NotImplementedException();
        }

        public LetasylIntegrationslovV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInLetasylIntegrationslovV1Facade()
        {
            throw new NotImplementedException();
        }

        public LetasylIntegrationslovV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInLetasylIntegrationslovV1Facade()
        {
            throw new NotImplementedException();
        }

        public MinPlanV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInMinPlanV1Facade()
        {
            throw new NotImplementedException();
        }

        public MinPlanV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInMinPlanV1Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInPlanV1Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInPlanV1Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV2Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInPlanV2Facade()
        {
            throw new NotImplementedException();
        }

        public PlanV2Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInPlanV2Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInRehabiliteringsforloebV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsforloebV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInRehabiliteringsforloebV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsindstillingV1Facade.CreateDynamicTextDtoWrapper GetDefaultDataForCreateTextInRehabiliteringsindstillingV1Facade()
        {
            throw new NotImplementedException();
        }

        public RehabiliteringsindstillingV1Facade.UpdateDynamicTextDtoWrapper GetDefaultDataForUpdateTextInRehabiliteringsindstillingV1Facade()
        {
            throw new NotImplementedException();
        }
    }
}
