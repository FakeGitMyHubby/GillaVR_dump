namespace System.ComponentModel;

public sealed class DefaultPropertyAttribute : Attribute
{
	public static readonly DefaultPropertyAttribute Default; //Field offset: 0x0
	private readonly string <Name>k__BackingField; //Field offset: 0x10

	public string Name
	{
		 get { } //Length: 8
	}

	private static DefaultPropertyAttribute() { }

	public DefaultPropertyAttribute(string name) { }

	public override bool Equals(object obj) { }

	public string get_Name() { }

	public override int GetHashCode() { }

}

