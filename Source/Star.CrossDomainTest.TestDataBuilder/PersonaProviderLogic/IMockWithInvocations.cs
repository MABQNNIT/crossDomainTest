namespace Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;

internal interface IMockWithInvocations<T>
{
    T Instance { get; }
    List<MethodInvocation> GetMethodInvocations();
}
