namespace System.Runtime.Serialization;

public sealed class OptionalFieldAttribute : Attribute
{
	private int versionAdded; //Field offset: 0x10

	public int VersionAdded
	{
		 set { } //Length: 104
	}

	public OptionalFieldAttribute() { }

	public void set_VersionAdded(int value) { }

}

