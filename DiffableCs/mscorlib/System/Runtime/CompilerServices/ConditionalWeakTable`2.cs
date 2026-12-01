namespace System.Runtime.CompilerServices;

public sealed class ConditionalWeakTable`2 : IElementReaderWriter<T>, T
{
	public delegate CreateValueCallback
	{

		public CreateValueCallback(object object, nint method) { }

		public virtual T Invoke(T key) { }

	}

	public struct YieldAwaiter : T, IElementReaderWriter<T>
	{
		private static readonly WaitCallback s_waitCallbackRunAction; //Field offset: 0x0
		private static readonly SendOrPostCallback s_sendOrPostCallbackRunAction; //Field offset: 0x8

		public bool IsCompleted
		{
			 get { } //Length: 8
		}

		private static YieldAwaiter() { }

		public bool get_IsCompleted() { }

		public void GetResult() { }

		public void OnCompleted(Action continuation) { }

		private static void QueueContinuation(Action continuation, bool flowContext) { }

		private static void RunAction(object state) { }

		public void UnsafeOnCompleted(Action continuation) { }

	}

	private Ephemeron[] data; //Field offset: 0x0
	private object _lock; //Field offset: 0x0
	private int size; //Field offset: 0x0

	public ConditionalWeakTable`2() { }

	public void Add(TKey key, TValue value) { }

	protected override void Finalize() { }

	public TValue GetValue(TKey key, CreateValueCallback<TKey, TValue> createValueCallback) { }

	private void RecomputeSize() { }

	private void Rehash() { }

	private void RehashWithoutResize() { }

	public bool Remove(TKey key) { }

	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public bool TryGetValue(TKey key, out TValue value) { }

}

