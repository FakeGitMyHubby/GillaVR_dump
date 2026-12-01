namespace Newtonsoft.Json.Serialization;

public class JsonArrayContract : JsonContainerContract
{
	private readonly Type <CollectionItemType>k__BackingField; //Field offset: 0xC0
	private readonly bool <IsMultidimensionalArray>k__BackingField; //Field offset: 0xC8
	private readonly Type _genericCollectionDefinitionType; //Field offset: 0xD0
	private Type _genericWrapperType; //Field offset: 0xD8
	private ObjectConstructor<object> _genericWrapperCreator; //Field offset: 0xE0
	private Func<object> _genericTemporaryCollectionCreator; //Field offset: 0xE8
	private readonly bool <IsArray>k__BackingField; //Field offset: 0xF0
	private readonly bool <ShouldCreateWrapper>k__BackingField; //Field offset: 0xF1
	private bool <CanDeserialize>k__BackingField; //Field offset: 0xF2
	private readonly ConstructorInfo _parameterizedConstructor; //Field offset: 0xF8
	private ObjectConstructor<object> _parameterizedCreator; //Field offset: 0x100
	private ObjectConstructor<object> _overrideCreator; //Field offset: 0x108
	private bool <HasParameterizedCreator>k__BackingField; //Field offset: 0x110

	internal bool CanDeserialize
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Type CollectionItemType
	{
		 get { } //Length: 8
	}

	public bool HasParameterizedCreator
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool HasParameterizedCreatorInternal
	{
		 get { } //Length: 128
	}

	internal bool IsArray
	{
		 get { } //Length: 8
	}

	public bool IsMultidimensionalArray
	{
		 get { } //Length: 8
	}

	public ObjectConstructor<object> OverrideCreator
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	internal ObjectConstructor<object> ParameterizedCreator
	{
		 get { } //Length: 200
	}

	internal bool ShouldCreateWrapper
	{
		 get { } //Length: 8
	}

	public JsonArrayContract(Type underlyingType) { }

	internal IList CreateTemporaryCollection() { }

	internal IWrappedCollection CreateWrapper(object list) { }

	internal bool get_CanDeserialize() { }

	public Type get_CollectionItemType() { }

	public bool get_HasParameterizedCreator() { }

	internal bool get_HasParameterizedCreatorInternal() { }

	internal bool get_IsArray() { }

	public bool get_IsMultidimensionalArray() { }

	public ObjectConstructor<object> get_OverrideCreator() { }

	internal ObjectConstructor<object> get_ParameterizedCreator() { }

	internal bool get_ShouldCreateWrapper() { }

	private void set_CanDeserialize(bool value) { }

	public void set_HasParameterizedCreator(bool value) { }

	public void set_OverrideCreator(ObjectConstructor<object> value) { }

	private void StoreFSharpListCreatorIfNecessary(Type underlyingType) { }

}

