namespace System.Runtime.Serialization;

public sealed class ExtensionDataObject
{
	private IList<ExtensionDataMember> members; //Field offset: 0x10

	internal IList<ExtensionDataMember> Members
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ExtensionDataObject() { }

	internal IList<ExtensionDataMember> get_Members() { }

	internal void set_Members(IList<ExtensionDataMember> value) { }

}

