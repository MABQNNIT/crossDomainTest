using Star.CrossDomainTest.WebApp2.BusinessLogic;

namespace Star.CrossDomainTest.WebApp.BusinessLogic
{

    public class ParameterValue : ICloneable<ParameterValue>
    {
        public required string Name { get; set; }
        public required bool Required { get; set; }
        public required object? Value { get; set; }
        public required Type Type { get; set; }
        //public string? StringValue { get => Value as string; set => Value = value; }
        //public bool? BooleanValue { get => Value as bool?; set => Value = value; }
        //public long? IntegerValue { get => Value as long?; set => Value = value; }
        //public decimal? DecimalValue { get => Value as decimal?; set => Value = value; }
        //public DateTime? DateTimeValue { get => Value as DateTime?; set => Value = value; }

        //public ParameterCategory Category => ParameterCategorizer.Categorize(Type);


        public ParameterValue Clone()
        {
            return new ParameterValue
            {
                Name = Name,
                Required = Required,
                Value = Value,
                Type = Type
            };
        }
    }
}