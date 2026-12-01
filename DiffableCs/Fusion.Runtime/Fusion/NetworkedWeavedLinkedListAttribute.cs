namespace Fusion;

public class NetworkedWeavedLinkedListAttribute : Attribute
{
	private readonly int <Capacity>k__BackingField; //Field offset: 0x10
	private readonly int <ElementWordCount>k__BackingField; //Field offset: 0x14
	private readonly Type <ElementReaderWriterType>k__BackingField; //Field offset: 0x18

	public int Capacity
	{
		 get { } //Length: 8
	}

	public Type ElementReaderWriterType
	{
		 get { } //Length: 8
	}

	public int ElementWordCount
	{
		 get { } //Length: 8
	}

	public NetworkedWeavedLinkedListAttribute(int capacity, int elementWordCount, Type elementReaderWriterType) { }

	public int get_Capacity() { }

	public Type get_ElementReaderWriterType() { }

	public int get_ElementWordCount() { }

}

