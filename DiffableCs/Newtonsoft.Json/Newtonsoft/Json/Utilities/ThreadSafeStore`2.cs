namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class ThreadSafeStore`2
{
	private readonly ConcurrentDictionary<TKey, TValue> _concurrentStore; //Field offset: 0x0
	private readonly Func<TKey, TValue> _creator; //Field offset: 0x0

	public ThreadSafeStore`2(Func<TKey, TValue> creator) { }

	public TValue Get(TKey key) { }

}

