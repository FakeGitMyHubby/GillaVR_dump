namespace Fusion;

internal class ObjectPool`1
{
	private readonly Stack<T> _pool; //Field offset: 0x0
	private readonly List<T> _all; //Field offset: 0x0

	public int CountActive
	{
		 get { } //Length: 44
	}

	public int CountAll
	{
		 get { } //Length: 24
	}

	public int CountInactive
	{
		 get { } //Length: 24
	}

	public ObjectPool`1(int initialCapacity = null) { }

	public T Get() { }

	public int get_CountActive() { }

	public int get_CountAll() { }

	public int get_CountInactive() { }

	public void Return(T item) { }

}

