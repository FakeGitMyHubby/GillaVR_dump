namespace Fusion;

public class FixedBufferPropertyAttribute : PropertyAttribute
{
	private readonly Type <Type>k__BackingField; //Field offset: 0x18
	private readonly Type <SurrogateType>k__BackingField; //Field offset: 0x20
	private readonly int <Capacity>k__BackingField; //Field offset: 0x28

	public int Capacity
	{
		 get { } //Length: 8
	}

	public Type SurrogateType
	{
		 get { } //Length: 8
	}

	public Type Type
	{
		 get { } //Length: 8
	}

	public FixedBufferPropertyAttribute(Type fieldType, Type surrogateType, int capacity) { }

	public int get_Capacity() { }

	public Type get_SurrogateType() { }

	public Type get_Type() { }

}

