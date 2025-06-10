namespace Star.CrossDomainTest.WebApp2.BusinessLogic.PersonaLogic;

public interface IMockWithInvocations<T>
{
    T Instance { get; }
    List<MethodInvocation> GetMethodInvocations();
}
