namespace System.ComponentModel;

public sealed class ReadOnlyAttribute : Attribute
{
	public static readonly ReadOnlyAttribute Yes; //Field offset: 0x0
	public static readonly ReadOnlyAttribute No; //Field offset: 0x8
	public static readonly ReadOnlyAttribute Default; //Field offset: 0x10
	private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x10

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	private static ReadOnlyAttribute() { }

	public ReadOnlyAttribute(bool isReadOnly) { }

	public override bool Equals(object value) { }

	public bool get_IsReadOnly() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

