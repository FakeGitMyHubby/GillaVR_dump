namespace Fusion;

[IsReadOnly]
internal struct NetworkInputMeta
{
	public readonly uint Key; //Field offset: 0x0
	public readonly int WordCount; //Field offset: 0x4
	public readonly Type Type; //Field offset: 0x8

	public NetworkInputMeta(uint key, int wordCount, Type type) { }

}

