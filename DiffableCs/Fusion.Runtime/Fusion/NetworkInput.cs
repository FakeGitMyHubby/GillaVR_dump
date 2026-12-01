namespace Fusion;

public struct NetworkInput
{
	private uint* _ptr; //Field offset: 0x0
	private int _wordCount; //Field offset: 0x8

	public uint* Data
	{
		 get { } //Length: 20
	}

	public bool IsValid
	{
		 get { } //Length: 16
	}

	internal uint* Ptr
	{
		 get { } //Length: 8
	}

	public Type Type
	{
		 get { } //Length: 156
	}

	internal int TypeKey
	{
		 get { } //Length: 24
		 set { } //Length: 16
	}

	public int WordCount
	{
		 get { } //Length: 8
	}

	public bool Convert() { }

	public bool Convert(Type type) { }

	internal static NetworkInput FromRaw(int* ptr, int wordCount) { }

	internal static NetworkInput FromRaw(uint* ptr, int wordCount) { }

	public T Get() { }

	public uint* get_Data() { }

	public bool get_IsValid() { }

	internal uint* get_Ptr() { }

	public Type get_Type() { }

	internal int get_TypeKey() { }

	public int get_WordCount() { }

	public bool Is() { }

	public bool Set(T value) { }

	internal bool Set(Type type, void* value) { }

	internal void set_TypeKey(int value) { }

	public bool TryGet(out T input) { }

	public bool TrySet(T input) { }

}

