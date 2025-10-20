namespace Star.CrossDomainTest.Common
{
    internal class PersonCentricDatabaseNameProvider : IPersonCentricDatabaseNameProvider
    {
        //TODO: Lav bedre implementation
        public IEnumerable<string> GetDatabaseNames()
        {
            yield return "Borgerindsats";
            yield return "Borgerkommunikation";
            yield return "Eksternedata";
            yield return "Eksternkommunikation";
            yield return "JobSearch";
            yield return "Kontaktforloeb";
            yield return "Match";
            yield return "Medlemskabstilknytning";
            yield return "Virksomhedsindsats";
            yield return "VisiteringOgStatus";
            yield return "Ydelsesudstilling";
        }
    }
}
