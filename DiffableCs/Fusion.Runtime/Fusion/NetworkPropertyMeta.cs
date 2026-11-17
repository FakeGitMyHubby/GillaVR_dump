namespace Fusion;

[IsReadOnly]
internal struct NetworkPropertyMeta
{
	public readonly int WordOffset; //Field offset: 0x0
	public readonly int WordCount; //Field offset: 0x4
	public readonly int Capacity; //Field offset: 0x8
	public readonly Type PropertyType; //Field offset: 0x10
	public readonly Type ValueReaderWriterType; //Field offset: 0x18
	public readonly Type KeyReaderWriterType; //Field offset: 0x20
	public readonly NetworkPropertyMetaFlags Flags; //Field offset: 0x28

	public NetworkPropertyMeta(int wordOffset, int wordCount, int capacity, Type propertyType, Type valueReaderWriterType, Type keyReaderWriterType, NetworkPropertyMetaFlags flags) { }

}

