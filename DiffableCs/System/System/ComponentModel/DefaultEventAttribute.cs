namespace System.ComponentModel;

public sealed class DefaultEventAttribute : Attribute
{
	public static readonly DefaultEventAttribute Default; //Field offset: 0x0
	private readonly string <Name>k__BackingField; //Field offset: 0x10

	public string Name
	{
		 get { } //Length: 8
	}

	private static DefaultEventAttribute() { }

	public DefaultEventAttribute(string name) { }

	public override bool Equals(object obj) { }

	public string get_Name() { }

	public override int GetHashCode() { }

}

