namespace System.Runtime.Serialization;

internal class ISerializableDataMember
{
	private string name; //Field offset: 0x10
	private IDataNode value; //Field offset: 0x18

	internal string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal IDataNode Value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ISerializableDataMember() { }

	internal string get_Name() { }

	internal IDataNode get_Value() { }

	internal void set_Name(string value) { }

	internal void set_Value(IDataNode value) { }

}

