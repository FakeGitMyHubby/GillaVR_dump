namespace System.Xml.Serialization;

internal class EnumMap : ObjectMap
{
	internal class SerializerData
	{
		public MethodInfo ReaderMethod; //Field offset: 0x10
		public Type WriterType; //Field offset: 0x18
		public MethodInfo WriterMethod; //Field offset: 0x20
		public XmlSerializerImplementation Implementation; //Field offset: 0x28

		public XmlSerializationWriter CreateWriter() { }

	}

	private readonly EnumMapMember[] _members; //Field offset: 0x10
	private readonly bool _isFlags; //Field offset: 0x18
	private readonly string[] _enumNames; //Field offset: 0x20
	private readonly string[] _xmlNames; //Field offset: 0x28
	private readonly long[] _values; //Field offset: 0x30

	public string[] EnumNames
	{
		 get { } //Length: 8
	}

	public bool IsFlags
	{
		 get { } //Length: 8
	}

	public long[] Values
	{
		 get { } //Length: 8
	}

	public string[] XmlNames
	{
		 get { } //Length: 8
	}

	public EnumMap(EnumMapMember[] members, bool isFlags) { }

	public string[] get_EnumNames() { }

	public bool get_IsFlags() { }

	public long[] get_Values() { }

	public string[] get_XmlNames() { }

	public string GetEnumName(string typeName, string xmlName) { }

	public string GetXmlName(string typeName, object enumValue) { }

}

