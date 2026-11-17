namespace Fusion;

[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct NetworkLinkedListReadOnly`1
{
	private const int COUNT = null; //Field offset: 0x0
	private const int HEAD = null; //Field offset: 0x0
	private const int TAIL = null; //Field offset: 0x0
	private const int PREV = null; //Field offset: 0x0
	private const int NEXT = null; //Field offset: 0x0
	private const int INVALID = null; //Field offset: 0x0
	private const int OFFSET = null; //Field offset: 0x0
	public const int ELEMENT_WORDS = null; //Field offset: 0x0
	public const int META_WORDS = null; //Field offset: 0x0
	private int* _data; //Field offset: 0x0
	private int _stride; //Field offset: 0x0
	private int _capacity; //Field offset: 0x0
	private IElementReaderWriter<T> _rw; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public int Count
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	private int Head
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	public T Item
	{
		 get { } //Length: 388
	}

	private int Tail
	{
		[IsReadOnly]
		 get { } //Length: 12
	}

	internal NetworkLinkedListReadOnly`1(byte* data, int capacity, IElementReaderWriter<T> rw) { }

	public bool Contains(T value) { }

	public bool Contains(T value, IEqualityComparer<T> comparer) { }

	private int* Entry(int index) { }

	public T Get(int index) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	public int get_Count() { }

	[IsReadOnly]
	private int get_Head() { }

	public T get_Item(int index) { }

	[IsReadOnly]
	private int get_Tail() { }

	private int* GetEntryByListIndex(int listIndex) { }

	public int IndexOf(T value) { }

	public int IndexOf(T value, IEqualityComparer<T> equalityComparer) { }

	private T Read(int* entry) { }

}

