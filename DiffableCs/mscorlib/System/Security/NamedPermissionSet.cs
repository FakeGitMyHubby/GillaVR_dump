namespace System.Security;

public sealed class NamedPermissionSet : PermissionSet
{
	private string name; //Field offset: 0x30
	private string description; //Field offset: 0x38

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	internal NamedPermissionSet() { }

	public NamedPermissionSet(string name, PermissionState state) { }

	public NamedPermissionSet(string name) { }

	public override bool Equals(object obj) { }

	public string get_Name() { }

	public override int GetHashCode() { }

	public void set_Name(string value) { }

	public override SecurityElement ToXml() { }

}

