namespace System.Runtime.CompilerServices;

public sealed class FixedBufferAttribute : Attribute
{
	private readonly Type <ElementType>k__BackingField; //Field offset: 0x10
	private readonly int <Length>k__BackingField; //Field offset: 0x18

	public Type ElementType
	{
		 get { } //Length: 8
	}

	public int Length
	{
		 get { } //Length: 8
	}

	public FixedBufferAttribute(Type elementType, int length) { }

	public Type get_ElementType() { }

	public int get_Length() { }

}

