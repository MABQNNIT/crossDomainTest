using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.DomainModel;
using System.Text;
using System.Text.Json;

namespace Star.CrossDomainTest.TestDataBuilder
{
    public class PersonaV2
    {
        public required string Name { get; set; }
        public string Description => BuilderInstructions.Select(x => x.MethodName).StringJoin(", ");
        public required IEnumerable<BuilderInstruction> BuilderInstructions { get; init; }

        public async Task Save(Func<string, byte[], Task> save)
        {
            string json = JsonSerializer.Serialize(this);
            byte[] fileBytes = Encoding.UTF8.GetBytes(json);
            string fileName = $"{Name}.json";

            await save(fileName, fileBytes);
        }

        public static async Task<PersonaV2> Load(Stream stream)
        {
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            return JsonSerializer.Deserialize<PersonaV2>(json);
        }

        public override string ToString() => Name;
    }
}
