namespace System.ComponentModel;

public sealed class ListBindableAttribute : Attribute
{
	public static readonly ListBindableAttribute Yes; //Field offset: 0x0
	public static readonly ListBindableAttribute No; //Field offset: 0x8
	public static readonly ListBindableAttribute Default; //Field offset: 0x10
	private bool _isDefault; //Field offset: 0x10
	private readonly bool <ListBindable>k__BackingField; //Field offset: 0x11

	public bool ListBindable
	{
		 get { } //Length: 8
	}

	private static ListBindableAttribute() { }

	public ListBindableAttribute(bool listBindable) { }

	public ListBindableAttribute(BindableSupport flags) { }

	public override bool Equals(object obj) { }

	public bool get_ListBindable() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

