namespace Fusion;

public class NetworkedWeavedDictionaryAttribute : Attribute
{
	private readonly int <Capacity>k__BackingField; //Field offset: 0x10
	private readonly int <KeyWordCount>k__BackingField; //Field offset: 0x14
	private readonly int <ValueWordCount>k__BackingField; //Field offset: 0x18
	private Type <KeyReaderWriterType>k__BackingField; //Field offset: 0x20
	private Type <ValueReaderWriterType>k__BackingField; //Field offset: 0x28

	public int Capacity
	{
		 get { } //Length: 8
	}

	public Type KeyReaderWriterType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int KeyWordCount
	{
		 get { } //Length: 8
	}

	public Type ValueReaderWriterType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int ValueWordCount
	{
		 get { } //Length: 8
	}

	public NetworkedWeavedDictionaryAttribute(int capacity, int keyWordCount, int elementWordCount, Type keyReaderWriterType, Type valueReaderWriterType) { }

	public int get_Capacity() { }

	public Type get_KeyReaderWriterType() { }

	public int get_KeyWordCount() { }

	public Type get_ValueReaderWriterType() { }

	public int get_ValueWordCount() { }

	public void set_KeyReaderWriterType(Type value) { }

	public void set_ValueReaderWriterType(Type value) { }

}

