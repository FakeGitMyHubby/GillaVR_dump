namespace Newtonsoft.Json;

public abstract class JsonContainerAttribute : Attribute
{
	private string <Id>k__BackingField; //Field offset: 0x10
	private string <Title>k__BackingField; //Field offset: 0x18
	private string <Description>k__BackingField; //Field offset: 0x20
	private Type <ItemConverterType>k__BackingField; //Field offset: 0x28
	private object[] <ItemConverterParameters>k__BackingField; //Field offset: 0x30
	private NamingStrategy <NamingStrategyInstance>k__BackingField; //Field offset: 0x38
	internal Nullable<bool> _isReference; //Field offset: 0x40
	internal Nullable<bool> _itemIsReference; //Field offset: 0x42
	internal Nullable<ReferenceLoopHandling> _itemReferenceLoopHandling; //Field offset: 0x44
	internal Nullable<TypeNameHandling> _itemTypeNameHandling; //Field offset: 0x4C
	private Type _namingStrategyType; //Field offset: 0x58
	private object[] _namingStrategyParameters; //Field offset: 0x60

	public string Description
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Id
	{
		 get { } //Length: 8
		 set { } //Length: 8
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

	internal NamingStrategy NamingStrategyInstance
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public object[] NamingStrategyParameters
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public Type NamingStrategyType
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public string Title
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected JsonContainerAttribute(string id) { }

	protected JsonContainerAttribute() { }

	public string get_Description() { }

	public string get_Id() { }

	public bool get_IsReference() { }

	public object[] get_ItemConverterParameters() { }

	public Type get_ItemConverterType() { }

	public bool get_ItemIsReference() { }

	public ReferenceLoopHandling get_ItemReferenceLoopHandling() { }

	public TypeNameHandling get_ItemTypeNameHandling() { }

	internal NamingStrategy get_NamingStrategyInstance() { }

	public object[] get_NamingStrategyParameters() { }

	public Type get_NamingStrategyType() { }

	public string get_Title() { }

	public void set_Description(string value) { }

	public void set_Id(string value) { }

	public void set_IsReference(bool value) { }

	public void set_ItemConverterParameters(object[] value) { }

	public void set_ItemConverterType(Type value) { }

	public void set_ItemIsReference(bool value) { }

	public void set_ItemReferenceLoopHandling(ReferenceLoopHandling value) { }

	public void set_ItemTypeNameHandling(TypeNameHandling value) { }

	internal void set_NamingStrategyInstance(NamingStrategy value) { }

	public void set_NamingStrategyParameters(object[] value) { }

	public void set_NamingStrategyType(Type value) { }

	public void set_Title(string value) { }

}

