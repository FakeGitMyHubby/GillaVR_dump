namespace System.Runtime.Serialization;

internal class ISerializableDataNode
{
	private string factoryTypeName; //Field offset: 0x50
	private string factoryTypeNamespace; //Field offset: 0x58
	private IList<ISerializableDataMember> members; //Field offset: 0x60

	internal string FactoryTypeName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal string FactoryTypeNamespace
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal IList<ISerializableDataMember> Members
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ISerializableDataNode() { }

	public override void Clear() { }

	internal string get_FactoryTypeName() { }

	internal string get_FactoryTypeNamespace() { }

	internal IList<ISerializableDataMember> get_Members() { }

	public override void GetData(ElementData element) { }

	internal void set_FactoryTypeName(string value) { }

	internal void set_FactoryTypeNamespace(string value) { }

	internal void set_Members(IList<ISerializableDataMember> value) { }

}

