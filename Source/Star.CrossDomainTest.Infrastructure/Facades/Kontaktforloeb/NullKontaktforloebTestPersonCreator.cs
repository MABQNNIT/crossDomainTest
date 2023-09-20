using Star.Foundation.CrossDomainTestFramework;
using Star.Kontaktforloeb.CrossDomainTest;
using Star.Kontaktforloeb.DomainModel.CodeLists.Static;

namespace Star.CrossDomainTest.Infrastructure.Facades.Kontaktforloeb
{
    internal class NullKontaktforloebTestPersonCreator : IKontaktforloebTestPersonCreator
    {
        public Task Create(IBuilderInput testPerson, ISecurityContext? securityContext = null) => Task.CompletedTask;

        public IKontaktforloebTestPersonCreator InKontaktgruppe(ContactGroupTypeCodeList kontaktgrupperType, DateTime? starttidspunkt = null, DateTime? sluttidspunkt = null) => this;

        public IKontaktforloebTestPersonCreator WithBooking(Guid indkaldelseIdentifier, Guid moedetilbudIdentifier) => this;

        public IKontaktforloebTestPersonCreator WithCustomIndkaldelse(Action<IIndkaldelseBuilder> builder) => this;

        public IKontaktforloebTestPersonCreator WithDefaultDeltagelsesvalg() => this;

        public IKontaktforloebTestPersonCreator WithDefaultIndkaldelse() => this;

        public IKontaktforloebTestPersonCreator WithDeltagelsesvalg() => this;

        public IKontaktforloebTestPersonCreator WithFravaer(AbsenceTypeCodeList fravaerType, DateTime startDato, DateTime? slutDato = null, bool aktivt = true, Guid? externalIdentifier = null) => this;

        public IKontaktforloebTestPersonCreator WithFravaer(AbsenceTypeCodeList fravaerstypeId, DateTime? starttidspunkt = null, DateTime? sluttidspunkt = null, Guid? externalIdentifier = null) => this;

        public IKontaktforloebTestPersonCreator WithFrist(Guid? fristIdentifier = null, DateTime? fristaktiveringsdato = null, DateTime? fristdato = null, FriststatusTypeCodeList friststatusType = FriststatusTypeCodeList.AktivFrist, SamtaleTypeCodeList samtaleType = SamtaleTypeCodeList.JobSamtale, Guid? indkaldelsesIdentifier = null, string berigtigelseskommentar = "TestBerigtigelseskommentar") => this;

        public IKontaktforloebTestPersonCreator WithFrist(Action<IFristBuilder> action) => this;

        public IKontaktforloebTestPersonCreator WithJobCenter(int jobCenterCode) => this;

        public IKontaktforloebTestPersonCreator WithJobCenter(string jobCenterCode) => this;

        public IKontaktforloebTestPersonCreator WithKontaktgruppe(ContactGroupTypeCodeList kontaktgruppeTypeId, DateTime? starttidspunkt = null, DateTime? sluttidspunkt = null) => this;

        public IKontaktforloebTestPersonCreator WithMoedetilbud(Action<IMoedeBuilder> action) => this;

        public IKontaktforloebTestPersonCreator WithPersonCivilRegistrationStatusType(PersonCivilRegistrationStatusTypeCodeList personCivilRegistrationStatus) => this;

        public IKontaktforloebTestPersonCreator WithPersonkategori(PersonCategoryTypeCodeList personkategoriTypeId, DateTime incidentDate) => this;

        public IKontaktforloebTestPersonCreator WithPersonkategori(PersonCategoryTypeCodeList personkategori, DateTime? incidentDate = null, Guid? externalIdentifier = null) => this;

        public IKontaktforloebTestPersonCreator WithPersonkategori(Star.Kontaktforloeb.DomainModel.CodeLists.Static.PersonCategoryTypeCodeList personkategoriTypeId, DateTime incidentDate) => this;

        public IKontaktforloebTestPersonCreator WithPersonkategori(Star.Kontaktforloeb.DomainModel.CodeLists.Static.PersonCategoryTypeCodeList personkategori, DateTime? incidentDate = null, Guid? externalIdentifier = null) => this;

        public IKontaktforloebTestPersonCreator WithTilmelding(ClientCategoryTypeCodeList clientCategoryTypeCodeList, DateTime? tilmeldingsdato = null, DateTime? afmeldingsdato = null) => this;

        public IKontaktforloebTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate, DateTime? endDate) => this;

        public IKontaktforloebTestPersonCreator WithUnemploymentFund(string unemploymentFundCode) => this;

        public IKontaktforloebTestPersonCreator WithUnemploymentFund(string unemploymentFundCode, DateTime startDate) => this;

        public IKontaktforloebTestPersonCreator WithUnemploymentFund(int unemploymentFundCode) => this;

        public IKontaktforloebTestPersonCreator WithUnemploymentFund(int unemploymentFundCode, DateTime startDate, DateTime? endDate = null) => this;
    }
}
