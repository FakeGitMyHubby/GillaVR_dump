namespace UnityEngine.Pool;

public class ObjectPool`1 : KVPair<TKey, TValue>, T, KVPair<TKey, TValue>
{
	internal readonly List<T> m_List; //Field offset: 0x0
	private readonly Func<T> m_CreateFunc; //Field offset: 0x0
	private readonly Action<T> m_ActionOnGet; //Field offset: 0x0
	private readonly Action<T> m_ActionOnRelease; //Field offset: 0x0
	private readonly Action<T> m_ActionOnDestroy; //Field offset: 0x0
	private readonly int m_MaxSize; //Field offset: 0x0
	internal bool m_CollectionCheck; //Field offset: 0x0
	internal T m_FreshlyReleased; //Field offset: 0x0
	private int <CountAll>k__BackingField; //Field offset: 0x0

	public int CountAll
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int CountInactive
	{
		 get { } //Length: 36
	}

	public ObjectPool`1(Func<T> createFunc, Action<T> actionOnGet = null, Action<T> actionOnRelease = null, Action<T> actionOnDestroy = null, bool collectionCheck = null, int defaultCapacity = null, int maxSize = null) { }

	public void Clear() { }

	public void Dispose() { }

	public T Get() { }

	public PooledObject<T> Get(out T v) { }

	public int get_CountAll() { }

	public int get_CountInactive() { }

	public void Release(T element) { }

	private void set_CountAll(int value) { }

}

