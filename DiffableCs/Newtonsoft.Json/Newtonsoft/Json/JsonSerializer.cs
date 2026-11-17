namespace Newtonsoft.Json;

[Nullable(0)]
[NullableContext(1)]
public class JsonSerializer
{
	internal TypeNameHandling _typeNameHandling; //Field offset: 0x10
	internal TypeNameAssemblyFormatHandling _typeNameAssemblyFormatHandling; //Field offset: 0x14
	internal PreserveReferencesHandling _preserveReferencesHandling; //Field offset: 0x18
	internal ReferenceLoopHandling _referenceLoopHandling; //Field offset: 0x1C
	internal MissingMemberHandling _missingMemberHandling; //Field offset: 0x20
	internal ObjectCreationHandling _objectCreationHandling; //Field offset: 0x24
	internal NullValueHandling _nullValueHandling; //Field offset: 0x28
	internal DefaultValueHandling _defaultValueHandling; //Field offset: 0x2C
	internal ConstructorHandling _constructorHandling; //Field offset: 0x30
	internal MetadataPropertyHandling _metadataPropertyHandling; //Field offset: 0x34
	[Nullable(2)]
	internal JsonConverterCollection _converters; //Field offset: 0x38
	internal IContractResolver _contractResolver; //Field offset: 0x40
	[Nullable(2)]
	internal ITraceWriter _traceWriter; //Field offset: 0x48
	[Nullable(2)]
	internal IEqualityComparer _equalityComparer; //Field offset: 0x50
	internal ISerializationBinder _serializationBinder; //Field offset: 0x58
	internal StreamingContext _context; //Field offset: 0x60
	[Nullable(2)]
	private IReferenceResolver _referenceResolver; //Field offset: 0x70
	private Nullable<Formatting> _formatting; //Field offset: 0x78
	private Nullable<DateFormatHandling> _dateFormatHandling; //Field offset: 0x80
	private Nullable<DateTimeZoneHandling> _dateTimeZoneHandling; //Field offset: 0x88
	private Nullable<DateParseHandling> _dateParseHandling; //Field offset: 0x90
	private Nullable<FloatFormatHandling> _floatFormatHandling; //Field offset: 0x98
	private Nullable<FloatParseHandling> _floatParseHandling; //Field offset: 0xA0
	private Nullable<StringEscapeHandling> _stringEscapeHandling; //Field offset: 0xA8
	private CultureInfo _culture; //Field offset: 0xB0
	private Nullable<int> _maxDepth; //Field offset: 0xB8
	private bool _maxDepthSet; //Field offset: 0xC0
	private Nullable<bool> _checkAdditionalContent; //Field offset: 0xC1
	[Nullable(2)]
	private string _dateFormatString; //Field offset: 0xC8
	private bool _dateFormatStringSet; //Field offset: 0xD0
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private EventHandler<ErrorEventArgs> Error; //Field offset: 0xD8

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public virtual event EventHandler<ErrorEventArgs> Error
	{
		[CompilerGenerated]
		 add { } //Length: 176
		[CompilerGenerated]
		 remove { } //Length: 176
	}

	[Obsolete("Binder is obsolete. Use SerializationBinder instead.")]
	public virtual SerializationBinder Binder
	{
		 get { } //Length: 248
		 set { } //Length: 248
	}

	public virtual bool CheckAdditionalContent
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public virtual ConstructorHandling ConstructorHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual StreamingContext Context
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public virtual IContractResolver ContractResolver
	{
		 get { } //Length: 8
		 set { } //Length: 176
	}

	public virtual JsonConverterCollection Converters
	{
		 get { } //Length: 108
	}

	public virtual CultureInfo Culture
	{
		 get { } //Length: 100
		 set { } //Length: 8
	}

	public virtual DateFormatHandling DateFormatHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public virtual string DateFormatString
	{
		 get { } //Length: 80
		 set { } //Length: 36
	}

	public virtual DateParseHandling DateParseHandling
	{
		 get { } //Length: 84
		 set { } //Length: 104
	}

	public virtual DateTimeZoneHandling DateTimeZoneHandling
	{
		 get { } //Length: 88
		 set { } //Length: 104
	}

	public virtual DefaultValueHandling DefaultValueHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	[Nullable(2)]
	public virtual IEqualityComparer EqualityComparer
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public virtual FloatFormatHandling FloatFormatHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public virtual FloatParseHandling FloatParseHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public virtual Formatting Formatting
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public virtual Nullable<int> MaxDepth
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public virtual MetadataPropertyHandling MetadataPropertyHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual MissingMemberHandling MissingMemberHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual NullValueHandling NullValueHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual ObjectCreationHandling ObjectCreationHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual PreserveReferencesHandling PreserveReferencesHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual ReferenceLoopHandling ReferenceLoopHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	[Nullable(2)]
	public virtual IReferenceResolver ReferenceResolver
	{
		[NullableContext(2)]
		 get { } //Length: 4
		[NullableContext(2)]
		 set { } //Length: 112
	}

	public virtual ISerializationBinder SerializationBinder
	{
		 get { } //Length: 8
		 set { } //Length: 112
	}

	public virtual StringEscapeHandling StringEscapeHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	[Nullable(2)]
	public virtual ITraceWriter TraceWriter
	{
		[NullableContext(2)]
		 get { } //Length: 8
		[NullableContext(2)]
		 set { } //Length: 8
	}

	[Obsolete("TypeNameAssemblyFormat is obsolete. Use TypeNameAssemblyFormatHandling instead.")]
	public virtual FormatterAssemblyStyle TypeNameAssemblyFormat
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual TypeNameAssemblyFormatHandling TypeNameAssemblyFormatHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public virtual TypeNameHandling TypeNameHandling
	{
		 get { } //Length: 8
		 set { } //Length: 92
	}

	public JsonSerializer() { }

	[CompilerGenerated]
	public virtual void add_Error(EventHandler<ErrorEventArgs> value) { }

	private static void ApplySerializerSettings(JsonSerializer serializer, JsonSerializerSettings settings) { }

	public static JsonSerializer Create() { }

	public static JsonSerializer Create(JsonSerializerSettings settings) { }

	public static JsonSerializer CreateDefault() { }

	public static JsonSerializer CreateDefault(JsonSerializerSettings settings) { }

	private TraceJsonReader CreateTraceJsonReader(JsonReader reader) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public T Deserialize(JsonReader reader) { }

	[DebuggerStepThrough]
	public object Deserialize(JsonReader reader) { }

	[DebuggerStepThrough]
	public object Deserialize(TextReader reader, Type objectType) { }

	[DebuggerStepThrough]
	[NullableContext(2)]
	public object Deserialize(JsonReader reader, Type objectType) { }

	[NullableContext(2)]
	internal virtual object DeserializeInternal(JsonReader reader, Type objectType) { }

	public virtual SerializationBinder get_Binder() { }

	public virtual bool get_CheckAdditionalContent() { }

	public virtual ConstructorHandling get_ConstructorHandling() { }

	public virtual StreamingContext get_Context() { }

	public virtual IContractResolver get_ContractResolver() { }

	public virtual JsonConverterCollection get_Converters() { }

	public virtual CultureInfo get_Culture() { }

	public virtual DateFormatHandling get_DateFormatHandling() { }

	public virtual string get_DateFormatString() { }

	public virtual DateParseHandling get_DateParseHandling() { }

	public virtual DateTimeZoneHandling get_DateTimeZoneHandling() { }

	public virtual DefaultValueHandling get_DefaultValueHandling() { }

	[NullableContext(2)]
	public virtual IEqualityComparer get_EqualityComparer() { }

	public virtual FloatFormatHandling get_FloatFormatHandling() { }

	public virtual FloatParseHandling get_FloatParseHandling() { }

	public virtual Formatting get_Formatting() { }

	public virtual Nullable<int> get_MaxDepth() { }

	public virtual MetadataPropertyHandling get_MetadataPropertyHandling() { }

	public virtual MissingMemberHandling get_MissingMemberHandling() { }

	public virtual NullValueHandling get_NullValueHandling() { }

	public virtual ObjectCreationHandling get_ObjectCreationHandling() { }

	public virtual PreserveReferencesHandling get_PreserveReferencesHandling() { }

	public virtual ReferenceLoopHandling get_ReferenceLoopHandling() { }

	[NullableContext(2)]
	public virtual IReferenceResolver get_ReferenceResolver() { }

	public virtual ISerializationBinder get_SerializationBinder() { }

	public virtual StringEscapeHandling get_StringEscapeHandling() { }

	[NullableContext(2)]
	public virtual ITraceWriter get_TraceWriter() { }

	public virtual FormatterAssemblyStyle get_TypeNameAssemblyFormat() { }

	public virtual TypeNameAssemblyFormatHandling get_TypeNameAssemblyFormatHandling() { }

	public virtual TypeNameHandling get_TypeNameHandling() { }

	internal JsonConverter GetMatchingConverter(Type type) { }

	internal static JsonConverter GetMatchingConverter(IList<JsonConverter> converters, Type objectType) { }

	internal IReferenceResolver GetReferenceResolver() { }

	internal bool IsCheckAdditionalContentSet() { }

	internal void OnError(ErrorEventArgs e) { }

	[DebuggerStepThrough]
	public void Populate(JsonReader reader, object target) { }

	[DebuggerStepThrough]
	public void Populate(TextReader reader, object target) { }

	internal virtual void PopulateInternal(JsonReader reader, object target) { }

	[CompilerGenerated]
	public virtual void remove_Error(EventHandler<ErrorEventArgs> value) { }

	[NullableContext(2)]
	private void ResetReader(JsonReader reader, CultureInfo previousCulture, Nullable<DateTimeZoneHandling> previousDateTimeZoneHandling, Nullable<DateParseHandling> previousDateParseHandling, Nullable<FloatParseHandling> previousFloatParseHandling, Nullable<int> previousMaxDepth, string previousDateFormatString) { }

	public void Serialize(TextWriter textWriter, object value) { }

	[NullableContext(2)]
	public void Serialize(JsonWriter jsonWriter, object value, Type objectType) { }

	public void Serialize(TextWriter textWriter, object value, Type objectType) { }

	public void Serialize(JsonWriter jsonWriter, object value) { }

	[NullableContext(2)]
	internal virtual void SerializeInternal(JsonWriter jsonWriter, object value, Type objectType) { }

	public virtual void set_Binder(SerializationBinder value) { }

	public virtual void set_CheckAdditionalContent(bool value) { }

	public virtual void set_ConstructorHandling(ConstructorHandling value) { }

	public virtual void set_Context(StreamingContext value) { }

	public virtual void set_ContractResolver(IContractResolver value) { }

	public virtual void set_Culture(CultureInfo value) { }

	public virtual void set_DateFormatHandling(DateFormatHandling value) { }

	public virtual void set_DateFormatString(string value) { }

	public virtual void set_DateParseHandling(DateParseHandling value) { }

	public virtual void set_DateTimeZoneHandling(DateTimeZoneHandling value) { }

	public virtual void set_DefaultValueHandling(DefaultValueHandling value) { }

	[NullableContext(2)]
	public virtual void set_EqualityComparer(IEqualityComparer value) { }

	public virtual void set_FloatFormatHandling(FloatFormatHandling value) { }

	public virtual void set_FloatParseHandling(FloatParseHandling value) { }

	public virtual void set_Formatting(Formatting value) { }

	public virtual void set_MaxDepth(Nullable<int> value) { }

	public virtual void set_MetadataPropertyHandling(MetadataPropertyHandling value) { }

	public virtual void set_MissingMemberHandling(MissingMemberHandling value) { }

	public virtual void set_NullValueHandling(NullValueHandling value) { }

	public virtual void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	public virtual void set_PreserveReferencesHandling(PreserveReferencesHandling value) { }

	public virtual void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	[NullableContext(2)]
	public virtual void set_ReferenceResolver(IReferenceResolver value) { }

	public virtual void set_SerializationBinder(ISerializationBinder value) { }

	public virtual void set_StringEscapeHandling(StringEscapeHandling value) { }

	[NullableContext(2)]
	public virtual void set_TraceWriter(ITraceWriter value) { }

	public virtual void set_TypeNameAssemblyFormat(FormatterAssemblyStyle value) { }

	public virtual void set_TypeNameAssemblyFormatHandling(TypeNameAssemblyFormatHandling value) { }

	public virtual void set_TypeNameHandling(TypeNameHandling value) { }

	[NullableContext(2)]
	internal void SetupReader(JsonReader reader, out CultureInfo previousCulture, out Nullable<DateTimeZoneHandling> previousDateTimeZoneHandling, out Nullable<DateParseHandling> previousDateParseHandling, out Nullable<FloatParseHandling> previousFloatParseHandling, out Nullable<int> previousMaxDepth, out string previousDateFormatString) { }

}

