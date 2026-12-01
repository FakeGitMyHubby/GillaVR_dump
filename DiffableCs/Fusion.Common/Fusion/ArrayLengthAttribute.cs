namespace Fusion;

public sealed class ArrayLengthAttribute : DecoratingPropertyAttribute
{
	private readonly int <MinLength>k__BackingField; //Field offset: 0x18
	private readonly int <MaxLength>k__BackingField; //Field offset: 0x1C

	public int MaxLength
	{
		 get { } //Length: 8
	}

	public int MinLength
	{
		 get { } //Length: 8
	}

	public ArrayLengthAttribute(int length) { }

	public ArrayLengthAttribute(int minLength, int maxLength) { }

	public int get_MaxLength() { }

	public int get_MinLength() { }

}

