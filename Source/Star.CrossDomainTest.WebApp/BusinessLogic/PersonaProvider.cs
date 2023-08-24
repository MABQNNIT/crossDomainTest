using Star.CrossDomainTest.WebApp.DomainModel;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{
    public class PersonaProvider : IPersonaProvider
    {
        public IEnumerable<PersonaModel> GetPersonas()
        {
            return new List<PersonaModel>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Age = 32, Cpr = "0101010000", Name = "Hans-Åge", MethodCalls = new List<MethodModel>
                    {
                        new()
                        {
                            MethodId = "a", MethodName = "WithCpr", Arguments = new List<MethodArgumentModel>
                            {
                                new()
                                {
                                    Name = "cpr",
                                    Value = "0101010000",
                                    CodeListItems = new List<CodeListItem>(),
                                    IsCodeList = false
                                }
                            },
                            Description = null
                        }
                    }
                }
            };
        }
    }
}
