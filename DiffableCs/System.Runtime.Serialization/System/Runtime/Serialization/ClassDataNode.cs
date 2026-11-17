namespace System.Runtime.Serialization;

internal class ClassDataNode
{
	private IList<ExtensionDataMember> members; //Field offset: 0x50

	internal IList<ExtensionDataMember> Members
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ClassDataNode() { }

	public override void Clear() { }

	internal IList<ExtensionDataMember> get_Members() { }

	internal void set_Members(IList<ExtensionDataMember> value) { }

}

