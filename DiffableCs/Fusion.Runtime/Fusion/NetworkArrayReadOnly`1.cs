namespace Fusion;

[DefaultMember("Item")]
[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct NetworkArrayReadOnly`1
{
	private readonly byte* _array; //Field offset: 0x0
	private readonly int _length; //Field offset: 0x0
	private readonly IElementReaderWriter<T> _readerWriter; //Field offset: 0x0

	public T Item
	{
		 get { } //Length: 244
	}

	public int Length
	{
		 get { } //Length: 8
	}

	internal NetworkArrayReadOnly`1(byte* array, int length, IElementReaderWriter<T> readerWriter) { }

	public T get_Item(int index) { }

	public int get_Length() { }

}

