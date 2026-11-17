namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal class JsonSerializerProxy : JsonSerializer
{
	[Nullable(2)]
	private readonly JsonSerializerInternalReader _serializerReader; //Field offset: 0xE0
	[Nullable(2)]
	private readonly JsonSerializerInternalWriter _serializerWriter; //Field offset: 0xE8
	internal readonly JsonSerializer _serializer; //Field offset: 0xF0

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public override event EventHandler<ErrorEventArgs> Error
	{
		 add { } //Length: 28
		 remove { } //Length: 28
	}

	[Obsolete("Binder is obsolete. Use SerializationBinder instead.")]
	public override SerializationBinder Binder
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public override bool CheckAdditionalContent
	{
		 get { } //Length: 32
		 set { } //Length: 36
	}

	public override ConstructorHandling ConstructorHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override StreamingContext Context
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override IContractResolver ContractResolver
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override JsonConverterCollection Converters
	{
		 get { } //Length: 32
	}

	public override CultureInfo Culture
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override DateFormatHandling DateFormatHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override string DateFormatString
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override DateParseHandling DateParseHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override DateTimeZoneHandling DateTimeZoneHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override DefaultValueHandling DefaultValueHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	[Nullable(2)]
	public override IEqualityComparer EqualityComparer
	{
		[NullableContext(2)]
		 get { } //Length: 32
		[NullableContext(2)]
		 set { } //Length: 32
	}

	public override FloatFormatHandling FloatFormatHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override FloatParseHandling FloatParseHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override Formatting Formatting
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override Nullable<int> MaxDepth
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override MetadataPropertyHandling MetadataPropertyHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override MissingMemberHandling MissingMemberHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override NullValueHandling NullValueHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override ObjectCreationHandling ObjectCreationHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override PreserveReferencesHandling PreserveReferencesHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override ReferenceLoopHandling ReferenceLoopHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	[Nullable(2)]
	public override IReferenceResolver ReferenceResolver
	{
		[NullableContext(2)]
		 get { } //Length: 28
		[NullableContext(2)]
		 set { } //Length: 28
	}

	public override ISerializationBinder SerializationBinder
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public override StringEscapeHandling StringEscapeHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	[Nullable(2)]
	public override ITraceWriter TraceWriter
	{
		[NullableContext(2)]
		 get { } //Length: 28
		[NullableContext(2)]
		 set { } //Length: 32
	}

	[Obsolete("TypeNameAssemblyFormat is obsolete. Use TypeNameAssemblyFormatHandling instead.")]
	public override FormatterAssemblyStyle TypeNameAssemblyFormat
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public override TypeNameHandling TypeNameHandling
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public JsonSerializerProxy(JsonSerializerInternalWriter serializerWriter) { }

	public JsonSerializerProxy(JsonSerializerInternalReader serializerReader) { }

	public override void add_Error(EventHandler<ErrorEventArgs> value) { }

	[NullableContext(2)]
	internal override object DeserializeInternal(JsonReader reader, Type objectType) { }

	public override SerializationBinder get_Binder() { }

	public override bool get_CheckAdditionalContent() { }

	public override ConstructorHandling get_ConstructorHandling() { }

	public override StreamingContext get_Context() { }

	public override IContractResolver get_ContractResolver() { }

	public override JsonConverterCollection get_Converters() { }

	public override CultureInfo get_Culture() { }

	public override DateFormatHandling get_DateFormatHandling() { }

	public override string get_DateFormatString() { }

	public override DateParseHandling get_DateParseHandling() { }

	public override DateTimeZoneHandling get_DateTimeZoneHandling() { }

	public override DefaultValueHandling get_DefaultValueHandling() { }

	[NullableContext(2)]
	public override IEqualityComparer get_EqualityComparer() { }

	public override FloatFormatHandling get_FloatFormatHandling() { }

	public override FloatParseHandling get_FloatParseHandling() { }

	public override Formatting get_Formatting() { }

	public override Nullable<int> get_MaxDepth() { }

	public override MetadataPropertyHandling get_MetadataPropertyHandling() { }

	public override MissingMemberHandling get_MissingMemberHandling() { }

	public override NullValueHandling get_NullValueHandling() { }

	public override ObjectCreationHandling get_ObjectCreationHandling() { }

	public override PreserveReferencesHandling get_PreserveReferencesHandling() { }

	public override ReferenceLoopHandling get_ReferenceLoopHandling() { }

	[NullableContext(2)]
	public override IReferenceResolver get_ReferenceResolver() { }

	public override ISerializationBinder get_SerializationBinder() { }

	public override StringEscapeHandling get_StringEscapeHandling() { }

	[NullableContext(2)]
	public override ITraceWriter get_TraceWriter() { }

	public override FormatterAssemblyStyle get_TypeNameAssemblyFormat() { }

	public override TypeNameAssemblyFormatHandling get_TypeNameAssemblyFormatHandling() { }

	public override TypeNameHandling get_TypeNameHandling() { }

	internal JsonSerializerInternalBase GetInternalSerializer() { }

	internal override void PopulateInternal(JsonReader reader, object target) { }

	public override void remove_Error(EventHandler<ErrorEventArgs> value) { }

	[NullableContext(2)]
	internal override void SerializeInternal(JsonWriter jsonWriter, object value, Type rootType) { }

	public override void set_Binder(SerializationBinder value) { }

	public override void set_CheckAdditionalContent(bool value) { }

	public override void set_ConstructorHandling(ConstructorHandling value) { }

	public override void set_Context(StreamingContext value) { }

	public override void set_ContractResolver(IContractResolver value) { }

	public override void set_Culture(CultureInfo value) { }

	public override void set_DateFormatHandling(DateFormatHandling value) { }

	public override void set_DateFormatString(string value) { }

	public override void set_DateParseHandling(DateParseHandling value) { }

	public override void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	public override void set_DefaultValueHandling(DefaultValueHandling value) { }

	[NullableContext(2)]
	public override void set_EqualityComparer(IEqualityComparer value) { }

	public override void set_FloatFormatHandling(FloatFormatHandling value) { }

	public override void set_FloatParseHandling(FloatParseHandling value) { }

	public override void set_Formatting(Formatting value) { }

	public override void set_MaxDepth(Nullable<int> value) { }

	public override void set_MetadataPropertyHandling(MetadataPropertyHandling value) { }

	public override void set_MissingMemberHandling(MissingMemberHandling value) { }

	public override void set_NullValueHandling(NullValueHandling value) { }

	public override void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	public override void set_PreserveReferencesHandling(PreserveReferencesHandling value) { }

	public override void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	[NullableContext(2)]
	public override void set_ReferenceResolver(IReferenceResolver value) { }

	public override void set_SerializationBinder(ISerializationBinder value) { }

	public override void set_StringEscapeHandling(StringEscapeHandling value) { }

	[NullableContext(2)]
	public override void set_TraceWriter(ITraceWriter value) { }

	public override void set_TypeNameAssemblyFormat(FormatterAssemblyStyle value) { }

	public override void set_TypeNameAssemblyFormatHandling(TypeNameAssemblyFormatHandling value) { }

	public override void set_TypeNameHandling(TypeNameHandling value) { }

}

