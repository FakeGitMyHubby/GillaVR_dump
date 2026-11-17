namespace Fusion;

[AttributeUsage(128)]
public class NetworkedWeavedLinkedListAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <Capacity>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly int <ElementWordCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly Type <ElementReaderWriterType>k__BackingField; //Field offset: 0x18

	public int Capacity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type ElementReaderWriterType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int ElementWordCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NetworkedWeavedLinkedListAttribute(int capacity, int elementWordCount, Type elementReaderWriterType) { }

	[CompilerGenerated]
	public int get_Capacity() { }

	[CompilerGenerated]
	public Type get_ElementReaderWriterType() { }

	[CompilerGenerated]
	public int get_ElementWordCount() { }

}

