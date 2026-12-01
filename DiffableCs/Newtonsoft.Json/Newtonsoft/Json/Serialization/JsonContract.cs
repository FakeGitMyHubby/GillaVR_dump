namespace Newtonsoft.Json.Serialization;

public abstract class JsonContract
{
	private sealed class <>c__DisplayClass57_0
	{
		public MethodInfo callbackMethodInfo; //Field offset: 0x10

		public <>c__DisplayClass57_0() { }

		internal void <CreateSerializationCallback>b__0(object o, StreamingContext context) { }

	}

	private sealed class <>c__DisplayClass81_0
	{
		public Func<object, object> specifiedPropertyGet; //Field offset: 0x10

		public <>c__DisplayClass81_0() { }

		internal bool <SetIsSpecifiedActions>b__0(object o) { }

	}

	internal bool IsNullable; //Field offset: 0x10
	internal bool IsConvertable; //Field offset: 0x11
	internal bool IsEnum; //Field offset: 0x12
	internal Type NonNullableUnderlyingType; //Field offset: 0x18
	internal ReadType InternalReadType; //Field offset: 0x20
	internal JsonContractType ContractType; //Field offset: 0x24
	internal bool IsReadOnlyOrFixedSize; //Field offset: 0x28
	internal bool IsSealed; //Field offset: 0x29
	internal bool IsInstantiable; //Field offset: 0x2A
	private List<SerializationCallback> _onDeserializedCallbacks; //Field offset: 0x30
	private List<SerializationCallback> _onDeserializingCallbacks; //Field offset: 0x38
	private List<SerializationCallback> _onSerializedCallbacks; //Field offset: 0x40
	private List<SerializationCallback> _onSerializingCallbacks; //Field offset: 0x48
	private List<SerializationErrorCallback> _onErrorCallbacks; //Field offset: 0x50
	private Type _createdType; //Field offset: 0x58
	private readonly Type <UnderlyingType>k__BackingField; //Field offset: 0x60
	private Nullable<bool> <IsReference>k__BackingField; //Field offset: 0x68
	private JsonConverter <Converter>k__BackingField; //Field offset: 0x70
	private JsonConverter <InternalConverter>k__BackingField; //Field offset: 0x78
	private Func<object> <DefaultCreator>k__BackingField; //Field offset: 0x80
	private bool <DefaultCreatorNonPublic>k__BackingField; //Field offset: 0x88

	public JsonConverter Converter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type CreatedType
	{
		 get { } //Length: 8
		 set { } //Length: 196
	}

	public Func<object> DefaultCreator
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool DefaultCreatorNonPublic
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public JsonConverter InternalConverter
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public Nullable<bool> IsReference
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public IList<SerializationCallback> OnDeserializedCallbacks
	{
		 get { } //Length: 132
	}

	public IList<SerializationCallback> OnDeserializingCallbacks
	{
		 get { } //Length: 132
	}

	public IList<SerializationErrorCallback> OnErrorCallbacks
	{
		 get { } //Length: 132
	}

	public IList<SerializationCallback> OnSerializedCallbacks
	{
		 get { } //Length: 132
	}

	public IList<SerializationCallback> OnSerializingCallbacks
	{
		 get { } //Length: 132
	}

	public Type UnderlyingType
	{
		 get { } //Length: 8
	}

	internal JsonContract(Type underlyingType) { }

	internal static SerializationCallback CreateSerializationCallback(MethodInfo callbackMethodInfo) { }

	internal static SerializationErrorCallback CreateSerializationErrorCallback(MethodInfo callbackMethodInfo) { }

	public JsonConverter get_Converter() { }

	public Type get_CreatedType() { }

	public Func<object> get_DefaultCreator() { }

	public bool get_DefaultCreatorNonPublic() { }

	public JsonConverter get_InternalConverter() { }

	public Nullable<bool> get_IsReference() { }

	public IList<SerializationCallback> get_OnDeserializedCallbacks() { }

	public IList<SerializationCallback> get_OnDeserializingCallbacks() { }

	public IList<SerializationErrorCallback> get_OnErrorCallbacks() { }

	public IList<SerializationCallback> get_OnSerializedCallbacks() { }

	public IList<SerializationCallback> get_OnSerializingCallbacks() { }

	public Type get_UnderlyingType() { }

	internal void InvokeOnDeserialized(object o, StreamingContext context) { }

	internal void InvokeOnDeserializing(object o, StreamingContext context) { }

	internal void InvokeOnError(object o, StreamingContext context, ErrorContext errorContext) { }

	internal void InvokeOnSerialized(object o, StreamingContext context) { }

	internal void InvokeOnSerializing(object o, StreamingContext context) { }

	public void set_Converter(JsonConverter value) { }

	public void set_CreatedType(Type value) { }

	public void set_DefaultCreator(Func<object> value) { }

	public void set_DefaultCreatorNonPublic(bool value) { }

	internal void set_InternalConverter(JsonConverter value) { }

	public void set_IsReference(Nullable<bool> value) { }

}

