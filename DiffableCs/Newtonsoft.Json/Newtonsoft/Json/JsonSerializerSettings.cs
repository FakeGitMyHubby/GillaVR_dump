namespace Newtonsoft.Json;

public class JsonSerializerSettings
{
	private struct <SkipAsync>d__1 : KeyValuePair<string, JToken>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public JsonReader <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x30
		private int <depth>5__2; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	internal const ReferenceLoopHandling DefaultReferenceLoopHandling = null; //Field offset: 0x0
	internal const int DefaultMaxDepth = null; //Field offset: 0x0
	internal const string DefaultDateFormatString = null; //Field offset: 0x0
	internal const bool DefaultCheckAdditionalContent = null; //Field offset: 0x0
	internal const TypeNameAssemblyFormatHandling DefaultTypeNameAssemblyFormatHandling = null; //Field offset: 0x0
	internal const StringEscapeHandling DefaultStringEscapeHandling = null; //Field offset: 0x0
	internal const FloatFormatHandling DefaultFloatFormatHandling = null; //Field offset: 0x0
	internal const FloatParseHandling DefaultFloatParseHandling = null; //Field offset: 0x0
	internal const DateParseHandling DefaultDateParseHandling = null; //Field offset: 0x0
	internal const DateFormatHandling DefaultDateFormatHandling = null; //Field offset: 0x0
	internal const DateTimeZoneHandling DefaultDateTimeZoneHandling = null; //Field offset: 0x0
	internal static readonly StreamingContext DefaultContext; //Field offset: 0x0
	internal const MetadataPropertyHandling DefaultMetadataPropertyHandling = null; //Field offset: 0x0
	internal const TypeNameHandling DefaultTypeNameHandling = null; //Field offset: 0x0
	internal const ConstructorHandling DefaultConstructorHandling = null; //Field offset: 0x0
	internal const PreserveReferencesHandling DefaultPreserveReferencesHandling = null; //Field offset: 0x0
	internal const ObjectCreationHandling DefaultObjectCreationHandling = null; //Field offset: 0x0
	internal const DefaultValueHandling DefaultDefaultValueHandling = null; //Field offset: 0x0
	internal const NullValueHandling DefaultNullValueHandling = null; //Field offset: 0x0
	internal const MissingMemberHandling DefaultMissingMemberHandling = null; //Field offset: 0x0
	internal const Formatting DefaultFormatting = null; //Field offset: 0x0
	internal static readonly CultureInfo DefaultCulture; //Field offset: 0x10
	internal Nullable<Formatting> _formatting; //Field offset: 0x10
	internal Nullable<DateFormatHandling> _dateFormatHandling; //Field offset: 0x18
	internal Nullable<DateTimeZoneHandling> _dateTimeZoneHandling; //Field offset: 0x20
	internal Nullable<DateParseHandling> _dateParseHandling; //Field offset: 0x28
	internal Nullable<FloatFormatHandling> _floatFormatHandling; //Field offset: 0x30
	internal Nullable<FloatParseHandling> _floatParseHandling; //Field offset: 0x38
	internal Nullable<StringEscapeHandling> _stringEscapeHandling; //Field offset: 0x40
	internal CultureInfo _culture; //Field offset: 0x48
	internal Nullable<bool> _checkAdditionalContent; //Field offset: 0x50
	internal Nullable<int> _maxDepth; //Field offset: 0x54
	internal bool _maxDepthSet; //Field offset: 0x5C
	internal string _dateFormatString; //Field offset: 0x60
	internal bool _dateFormatStringSet; //Field offset: 0x68
	internal Nullable<TypeNameAssemblyFormatHandling> _typeNameAssemblyFormatHandling; //Field offset: 0x6C
	internal Nullable<DefaultValueHandling> _defaultValueHandling; //Field offset: 0x74
	internal Nullable<PreserveReferencesHandling> _preserveReferencesHandling; //Field offset: 0x7C
	internal Nullable<NullValueHandling> _nullValueHandling; //Field offset: 0x84
	internal Nullable<ObjectCreationHandling> _objectCreationHandling; //Field offset: 0x8C
	internal Nullable<MissingMemberHandling> _missingMemberHandling; //Field offset: 0x94
	internal Nullable<ReferenceLoopHandling> _referenceLoopHandling; //Field offset: 0x9C
	internal Nullable<StreamingContext> _context; //Field offset: 0xA8
	internal Nullable<ConstructorHandling> _constructorHandling; //Field offset: 0xC0
	internal Nullable<TypeNameHandling> _typeNameHandling; //Field offset: 0xC8
	internal Nullable<MetadataPropertyHandling> _metadataPropertyHandling; //Field offset: 0xD0
	private IList<JsonConverter> <Converters>k__BackingField; //Field offset: 0xD8
	private IContractResolver <ContractResolver>k__BackingField; //Field offset: 0xE0
	private IEqualityComparer <EqualityComparer>k__BackingField; //Field offset: 0xE8
	private Func<IReferenceResolver> <ReferenceResolverProvider>k__BackingField; //Field offset: 0xF0
	private ITraceWriter <TraceWriter>k__BackingField; //Field offset: 0xF8
	private ISerializationBinder <SerializationBinder>k__BackingField; //Field offset: 0x100
	private EventHandler<ErrorEventArgs> <Error>k__BackingField; //Field offset: 0x108

	public SerializationBinder Binder
	{
		 get { } //Length: 200
		 set { } //Length: 124
	}

	public bool CheckAdditionalContent
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public ConstructorHandling ConstructorHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public StreamingContext Context
	{
		 get { } //Length: 144
		 set { } //Length: 144
	}

	public IContractResolver ContractResolver
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IList<JsonConverter> Converters
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public CultureInfo Culture
	{
		 get { } //Length: 100
		 set { } //Length: 8
	}

	public DateFormatHandling DateFormatHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public string DateFormatString
	{
		 get { } //Length: 80
		 set { } //Length: 36
	}

	public DateParseHandling DateParseHandling
	{
		 get { } //Length: 84
		 set { } //Length: 104
	}

	public DateTimeZoneHandling DateTimeZoneHandling
	{
		 get { } //Length: 88
		 set { } //Length: 104
	}

	public DefaultValueHandling DefaultValueHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public IEqualityComparer EqualityComparer
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EventHandler<ErrorEventArgs> Error
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public FloatFormatHandling FloatFormatHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public FloatParseHandling FloatParseHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public Formatting Formatting
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public Nullable<int> MaxDepth
	{
		 get { } //Length: 108
		 set { } //Length: 196
	}

	public MetadataPropertyHandling MetadataPropertyHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public MissingMemberHandling MissingMemberHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public NullValueHandling NullValueHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public ObjectCreationHandling ObjectCreationHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public PreserveReferencesHandling PreserveReferencesHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public ReferenceLoopHandling ReferenceLoopHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public IReferenceResolver ReferenceResolver
	{
		 get { } //Length: 32
		 set { } //Length: 224
	}

	public Func<IReferenceResolver> ReferenceResolverProvider
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ISerializationBinder SerializationBinder
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public StringEscapeHandling StringEscapeHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public ITraceWriter TraceWriter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public FormatterAssemblyStyle TypeNameAssemblyFormat
	{
		 get { } //Length: 60
		 set { } //Length: 4
	}

	public TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public TypeNameHandling TypeNameHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	private static JsonSerializerSettings() { }

	public JsonSerializerSettings(JsonSerializerSettings original) { }

	public JsonSerializerSettings() { }

	public SerializationBinder get_Binder() { }

	public bool get_CheckAdditionalContent() { }

	public ConstructorHandling get_ConstructorHandling() { }

	public StreamingContext get_Context() { }

	public IContractResolver get_ContractResolver() { }

	public IList<JsonConverter> get_Converters() { }

	public CultureInfo get_Culture() { }

	public DateFormatHandling get_DateFormatHandling() { }

	public string get_DateFormatString() { }

	public DateParseHandling get_DateParseHandling() { }

	public DateTimeZoneHandling get_DateTimeZoneHandling() { }

	public DefaultValueHandling get_DefaultValueHandling() { }

	public IEqualityComparer get_EqualityComparer() { }

	public EventHandler<ErrorEventArgs> get_Error() { }

	public FloatFormatHandling get_FloatFormatHandling() { }

	public FloatParseHandling get_FloatParseHandling() { }

	public Formatting get_Formatting() { }

	public Nullable<int> get_MaxDepth() { }

	public MetadataPropertyHandling get_MetadataPropertyHandling() { }

	public MissingMemberHandling get_MissingMemberHandling() { }

	public NullValueHandling get_NullValueHandling() { }

	public ObjectCreationHandling get_ObjectCreationHandling() { }

	public PreserveReferencesHandling get_PreserveReferencesHandling() { }

	public ReferenceLoopHandling get_ReferenceLoopHandling() { }

	public IReferenceResolver get_ReferenceResolver() { }

	public Func<IReferenceResolver> get_ReferenceResolverProvider() { }

	public ISerializationBinder get_SerializationBinder() { }

	public StringEscapeHandling get_StringEscapeHandling() { }

	public ITraceWriter get_TraceWriter() { }

	public FormatterAssemblyStyle get_TypeNameAssemblyFormat() { }

	public TypeNameAssemblyFormatHandling get_TypeNameAssemblyFormatHandling() { }

	public TypeNameHandling get_TypeNameHandling() { }

	public void set_Binder(SerializationBinder value) { }

	public void set_CheckAdditionalContent(bool value) { }

	public void set_ConstructorHandling(ConstructorHandling value) { }

	public void set_Context(StreamingContext value) { }

	public void set_ContractResolver(IContractResolver value) { }

	public void set_Converters(IList<JsonConverter> value) { }

	public void set_Culture(CultureInfo value) { }

	public void set_DateFormatHandling(DateFormatHandling value) { }

	public void set_DateFormatString(string value) { }

	public void set_DateParseHandling(DateParseHandling value) { }

	public void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	public void set_DefaultValueHandling(DefaultValueHandling value) { }

	public void set_EqualityComparer(IEqualityComparer value) { }

	public void set_Error(EventHandler<ErrorEventArgs> value) { }

	public void set_FloatFormatHandling(FloatFormatHandling value) { }

	public void set_FloatParseHandling(FloatParseHandling value) { }

	public void set_Formatting(Formatting value) { }

	public void set_MaxDepth(Nullable<int> value) { }

	public void set_MetadataPropertyHandling(MetadataPropertyHandling value) { }

	public void set_MissingMemberHandling(MissingMemberHandling value) { }

	public void set_NullValueHandling(NullValueHandling value) { }

	public void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	public void set_PreserveReferencesHandling(PreserveReferencesHandling value) { }

	public void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	public void set_ReferenceResolver(IReferenceResolver value) { }

	public void set_ReferenceResolverProvider(Func<IReferenceResolver> value) { }

	public void set_SerializationBinder(ISerializationBinder value) { }

	public void set_StringEscapeHandling(StringEscapeHandling value) { }

	public void set_TraceWriter(ITraceWriter value) { }

	public void set_TypeNameAssemblyFormat(FormatterAssemblyStyle value) { }

	public void set_TypeNameAssemblyFormatHandling(TypeNameAssemblyFormatHandling value) { }

	public void set_TypeNameHandling(TypeNameHandling value) { }

}

