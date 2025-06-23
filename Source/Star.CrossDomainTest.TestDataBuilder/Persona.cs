using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
using System.Text;

namespace Star.CrossDomainTest.TestDataBuilder
{
    public class Persona
    {
        public required string Name { get; set; }
        public string Description => BuilderMethodInvocations.Select(x => x.MethodName).StringJoin(", ");
        public required IEnumerable<BuilderMethodInvocation> BuilderMethodInvocations { get; init; }

        public async Task Save(Func<string, byte[], Task> save)
        {
            string json = PersonaSerializer.Serialize(this);
            byte[] fileBytes = Encoding.UTF8.GetBytes(json);
            string fileName = $"{Name}.json";

            await save(fileName, fileBytes);
        }

        public static async Task<Persona> Load(Stream stream)
        {
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            return PersonaSerializer.Deserialize(json);
        }

        public override string ToString() => Name;
    }
}
