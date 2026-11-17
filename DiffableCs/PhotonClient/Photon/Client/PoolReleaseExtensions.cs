namespace Photon.Client;

[Extension]
internal static class PoolReleaseExtensions
{

	[Extension]
	internal static void ReleaseAndClear(List<T> list, Pool<T> pool) { }

	[Extension]
	internal static void ReleaseAndClear(Queue<T> queue, Pool<T> pool) { }

	[Extension]
	internal static void ReleaseAndClear(ConcurrentQueue<T> queue, Pool<T> pool) { }

	[Extension]
	internal static void ReleaseValuesAndClear(NonAllocDictionary<K, V> dict, Pool<V> pool) { }

}

