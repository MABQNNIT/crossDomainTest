using Star.CrossDomainTest.Common.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
using Star.CrossDomainTest.TestDataBuilder.PersonaProviderLogic;
using System.Text;
using System.Text.Json;

namespace Star.CrossDomainTest.TestDataBuilder
{
    public class Persona
    {
        public required string Name { get; init; }
        public string Description => BuilderInstructions.Select(x => x.MethodName).StringJoin(", ");
        public required IEnumerable<BuilderInstruction> BuilderInstructions { get; init; }

        internal Persona()
        {
        }

        public async Task Save(Func<string, byte[], Task> save)
        {
            string json = JsonSerializer.Serialize(BuilderInstructions);
            byte[] fileBytes = Encoding.UTF8.GetBytes(json);
            string fileName = $"{Name}.json";

            await save(fileName, fileBytes);
        }

        public static async Task<Persona> Load(Stream stream)
        {
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            var builderInstructions = JsonSerializer.Deserialize<IEnumerable<BuilderInstruction>>(json) ?? throw new InvalidOperationException("Unable to deserialize builder instrictions");
            return PersonaBuilder.BuildPersona(builderInstructions);
        }

        public override string ToString() => Name;
    }
}
