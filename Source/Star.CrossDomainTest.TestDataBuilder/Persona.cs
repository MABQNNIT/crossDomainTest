using Star.CrossDomainTest.TestDataBuilder.BuilderInvocation;
using Star.CrossDomainTest.TestDataBuilder.JsonSerialization;
using System.Text;
using System.Text.Json;

namespace Star.CrossDomainTest.TestDataBuilder
{
    public class Persona
    {
        public required string Name { get; set; }
        public required string Description { get; set; }
        public required BuilderMethodInvocation[] BuilderMethodInvocations { get; set; }

        public async Task Save(Func<string, byte[], Task> save)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            options.Converters.Add(new TypeJsonConverter());

            string json = JsonSerializer.Serialize(this, options);
            byte[] fileBytes = Encoding.UTF8.GetBytes(json);
            string fileName = $"{Name}.json";

            await save(fileName, fileBytes);
        }

        public static async Task<Persona> Load(Stream stream)
        {
            using var reader = new StreamReader(stream);
            var json = await reader.ReadToEndAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new TypeJsonConverter());
            //options.Converters.Add(new FlexibleIntConverter());

            return JsonSerializer.Deserialize<Persona>(json, options);
        }
    }
}