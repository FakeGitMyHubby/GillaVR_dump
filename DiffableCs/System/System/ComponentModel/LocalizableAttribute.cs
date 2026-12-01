namespace System.ComponentModel;

public sealed class LocalizableAttribute : Attribute
{
	public static readonly LocalizableAttribute Yes; //Field offset: 0x0
	public static readonly LocalizableAttribute No; //Field offset: 0x8
	public static readonly LocalizableAttribute Default; //Field offset: 0x10
	private readonly bool <IsLocalizable>k__BackingField; //Field offset: 0x10

	public bool IsLocalizable
	{
		 get { } //Length: 8
	}

	private static LocalizableAttribute() { }

	public LocalizableAttribute(bool isLocalizable) { }

	public override bool Equals(object obj) { }

	public bool get_IsLocalizable() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

