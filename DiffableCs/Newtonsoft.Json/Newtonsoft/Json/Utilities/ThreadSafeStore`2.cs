namespace Newtonsoft.Json.Utilities;

internal class ThreadSafeStore`2
{
	private readonly ConcurrentDictionary<T1, T2> _concurrentStore; //Field offset: 0x0
	private readonly Func<T1, T2> _creator; //Field offset: 0x0

	public ThreadSafeStore`2(Func<T1, T2> creator) { }

	public T2 Get(T1 key) { }

}

