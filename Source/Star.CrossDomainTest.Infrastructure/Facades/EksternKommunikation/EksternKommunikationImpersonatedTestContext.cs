namespace Star.CrossDomainTest.Infrastructure.Facades.EksternKommunikation;

public class EksternKommunikationImpersonatedTestContext : ImpersonatedTestContextBase<EksternKommunikationFacades>
{
    public EksternKommunikationImpersonatedTestContext(EksternKommunikationFacades facades) : base(facades)
    {
    }
}