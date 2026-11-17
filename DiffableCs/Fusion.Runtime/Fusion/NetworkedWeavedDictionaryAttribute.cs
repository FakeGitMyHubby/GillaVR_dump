namespace Fusion;

[AttributeUsage(128)]
public class NetworkedWeavedDictionaryAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <Capacity>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <KeyWordCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <ValueWordCount>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private Type <KeyReaderWriterType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private Type <ValueReaderWriterType>k__BackingField; //Field offset: 0x28

	public int Capacity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type KeyReaderWriterType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int KeyWordCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type ValueReaderWriterType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int ValueWordCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkedWeavedDictionaryAttribute(int capacity, int keyWordCount, int elementWordCount, Type keyReaderWriterType, Type valueReaderWriterType) { }

	[CompilerGenerated]
	public int get_Capacity() { }

	[CompilerGenerated]
	public Type get_KeyReaderWriterType() { }

	[CompilerGenerated]
	public int get_KeyWordCount() { }

	[CompilerGenerated]
	public Type get_ValueReaderWriterType() { }

	[CompilerGenerated]
	public int get_ValueWordCount() { }

	[CompilerGenerated]
	public void set_KeyReaderWriterType(Type value) { }

	[CompilerGenerated]
	public void set_ValueReaderWriterType(Type value) { }

}

