namespace Fusion;

public struct NetworkInput
{
	private uint* _ptr; //Field offset: 0x0
	private int _wordCount; //Field offset: 0x8

	public uint* Data
	{
		[IsReadOnly]
		 get { } //Length: 20
	}

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	internal uint* Ptr
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public Type Type
	{
		[IsReadOnly]
		 get { } //Length: 156
	}

	internal int TypeKey
	{
		[IsReadOnly]
		 get { } //Length: 24
		 set { } //Length: 16
	}

	public int WordCount
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public bool Convert() { }

	public bool Convert(Type type) { }

	internal static NetworkInput FromRaw(int* ptr, int wordCount) { }

	internal static NetworkInput FromRaw(uint* ptr, int wordCount) { }

	public T Get() { }

	[IsReadOnly]
	public uint* get_Data() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	internal uint* get_Ptr() { }

	[IsReadOnly]
	public Type get_Type() { }

	[IsReadOnly]
	internal int get_TypeKey() { }

	[IsReadOnly]
	public int get_WordCount() { }

	public bool Is() { }

	public bool Set(T value) { }

	internal bool Set(Type type, void* value) { }

	internal void set_TypeKey(int value) { }

	public bool TryGet(out T input) { }

	public bool TrySet(T input) { }

}

