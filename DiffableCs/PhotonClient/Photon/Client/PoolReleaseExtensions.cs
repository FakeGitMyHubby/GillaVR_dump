namespace Photon.Client;

internal static class PoolReleaseExtensions
{

	internal static void ReleaseAndClear(List<T> list, Pool<T> pool) { }

	internal static void ReleaseAndClear(Queue<T> queue, Pool<T> pool) { }

	internal static void ReleaseAndClear(ConcurrentQueue<T> queue, Pool<T> pool) { }

	internal static void ReleaseValuesAndClear(NonAllocDictionary<T, T> dict, Pool<T> pool) { }

}

