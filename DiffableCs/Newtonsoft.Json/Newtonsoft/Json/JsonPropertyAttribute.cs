namespace Newtonsoft.Json;

public sealed class JsonPropertyAttribute : Attribute
{
	internal Nullable<NullValueHandling> _nullValueHandling; //Field offset: 0x10
	internal Nullable<DefaultValueHandling> _defaultValueHandling; //Field offset: 0x18
	internal Nullable<ReferenceLoopHandling> _referenceLoopHandling; //Field offset: 0x20
	internal Nullable<ObjectCreationHandling> _objectCreationHandling; //Field offset: 0x28
	internal Nullable<TypeNameHandling> _typeNameHandling; //Field offset: 0x30
	internal Nullable<bool> _isReference; //Field offset: 0x38
	internal Nullable<int> _order; //Field offset: 0x3C
	internal Nullable<Required> _required; //Field offset: 0x44
	internal Nullable<bool> _itemIsReference; //Field offset: 0x4C
	internal Nullable<ReferenceLoopHandling> _itemReferenceLoopHandling; //Field offset: 0x50
	internal Nullable<TypeNameHandling> _itemTypeNameHandling; //Field offset: 0x58
	private Type <ItemConverterType>k__BackingField; //Field offset: 0x60
	private object[] <ItemConverterParameters>k__BackingField; //Field offset: 0x68
	private Type <NamingStrategyType>k__BackingField; //Field offset: 0x70
	private object[] <NamingStrategyParameters>k__BackingField; //Field offset: 0x78
	private string <PropertyName>k__BackingField; //Field offset: 0x80

	public DefaultValueHandling DefaultValueHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public bool IsReference
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public object[] ItemConverterParameters
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type ItemConverterType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ItemIsReference
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public ReferenceLoopHandling ItemReferenceLoopHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public TypeNameHandling ItemTypeNameHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public object[] NamingStrategyParameters
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type NamingStrategyType
	{
		 get { } //Length: 8
		 set { } //Length: 8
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

	public int Order
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public string PropertyName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ReferenceLoopHandling ReferenceLoopHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public Required Required
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public TypeNameHandling TypeNameHandling
	{
		 get { } //Length: 60
		 set { } //Length: 104
	}

	public JsonPropertyAttribute(string propertyName) { }

	public JsonPropertyAttribute() { }

	public DefaultValueHandling get_DefaultValueHandling() { }

	public bool get_IsReference() { }

	public object[] get_ItemConverterParameters() { }

	public Type get_ItemConverterType() { }

	public bool get_ItemIsReference() { }

	public ReferenceLoopHandling get_ItemReferenceLoopHandling() { }

	public TypeNameHandling get_ItemTypeNameHandling() { }

	public object[] get_NamingStrategyParameters() { }

	public Type get_NamingStrategyType() { }

	public NullValueHandling get_NullValueHandling() { }

	public ObjectCreationHandling get_ObjectCreationHandling() { }

	public int get_Order() { }

	public string get_PropertyName() { }

	public ReferenceLoopHandling get_ReferenceLoopHandling() { }

	public Required get_Required() { }

	public TypeNameHandling get_TypeNameHandling() { }

	public void set_DefaultValueHandling(DefaultValueHandling value) { }

	public void set_IsReference(bool value) { }

	public void set_ItemConverterParameters(object[] value) { }

	public void set_ItemConverterType(Type value) { }

	public void set_ItemIsReference(bool value) { }

	public void set_ItemReferenceLoopHandling(ReferenceLoopHandling value) { }

	public void set_ItemTypeNameHandling(TypeNameHandling value) { }

	public void set_NamingStrategyParameters(object[] value) { }

	public void set_NamingStrategyType(Type value) { }

	public void set_NullValueHandling(NullValueHandling value) { }

	public void set_ObjectCreationHandling(ObjectCreationHandling value) { }

	public void set_Order(int value) { }

	public void set_PropertyName(string value) { }

	public void set_ReferenceLoopHandling(ReferenceLoopHandling value) { }

	public void set_Required(Required value) { }

	public void set_TypeNameHandling(TypeNameHandling value) { }

}

