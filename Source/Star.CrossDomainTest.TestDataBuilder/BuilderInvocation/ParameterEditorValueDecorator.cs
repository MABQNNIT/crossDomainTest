//using Star.CrossDomainTest.TestDataBuilder.DomainModel;

//namespace Star.CrossDomainTest.TestDataBuilder.BuilderInvocation
//{
//    public class ParameterEditorValueDecorator
//    {
//        private readonly ParameterValue _inner;

//        public ParameterEditorValueDecorator(ParameterValue parameterValue)
//        {
//            _inner = parameterValue;
//        }

//        public Type Type => _inner.Type;
//        public string Name => _inner.Name;
//        public bool Required => _inner.Required;

//        public ParameterCategory Category => ParameterCategorizer.Categorize(Type);

//        public string? StringValue { get => _inner.Value as string; set => _inner.Value = value; }
//        public string? GuidValue { get => (_inner.Value as Guid?).ToString(); set => _inner.Value = Guid.TryParse(value, out Guid guid) ? guid : null; }
//        public bool? BooleanValue { get => _inner.Value as bool?; set => _inner.Value = value; }
//        public int? IntValue { get => _inner.Value as int?; set => _inner.Value = value; }
//        public string? EnumValue { get => (_inner.Value as int?)?.ToString(); set => _inner.Value = value != null ? (int)Enum.Parse(Type.GetUnderlyingType(), value) : null; }
//        public int? ShortValue { get => _inner.Value as short?; set => _inner.Value = value; }
//        public float? FloatValue { get => _inner.Value as float?; set => _inner.Value = value; }
//        public double? DoubleValue { get => _inner.Value as double?; set => _inner.Value = value; }
//        public decimal? DecimalValue { get => _inner.Value as decimal?; set => _inner.Value = value; }
//        public byte[]? ByteArrayValue { get => _inner.Value as byte[]; set => _inner.Value = value; }
//        public DateTime? DateTimeValue { get => _inner.Value as DateTime?; set => _inner.Value = value; }
//        public DateTime? DateOnlyValue { get => (_inner.Value as DateOnly?)?.ToDateTime(); set => _inner.Value = value?.ToDateOnly(); }
//    }
//}