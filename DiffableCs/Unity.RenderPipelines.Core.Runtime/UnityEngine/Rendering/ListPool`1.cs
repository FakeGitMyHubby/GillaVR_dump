namespace UnityEngine.Rendering;

public static class ListPool`1
{
	public struct PooledObject : IEquatable<TKey>
	{
		private readonly T m_ToReturn; //Field offset: 0x0
		private readonly ObjectPool<T> m_Pool; //Field offset: 0x0

		internal PooledObject(T value, ObjectPool<T> pool) { }

		private void System.IDisposable.Dispose() { }

	}

	private static readonly ObjectPool<List<T>> s_Pool; //Field offset: 0x0

	private static ListPool`1() { }

	public static List<T> Get() { }

	public static PooledObject<List<T>> Get(out List<T> value) { }

	public static void Release(List<T> toRelease) { }

}

