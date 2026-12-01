namespace System.Dynamic.Utils;

internal sealed class CacheDict`2
{
	private sealed class <GetExpandoEnumerator>d__51 : T, List<RenderGraphPass>, T
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, object> <>2__current; //Field offset: 0x18
		public ExpandoObject <>4__this; //Field offset: 0x28
		public int version; //Field offset: 0x30
		public ExpandoData data; //Field offset: 0x38
		private int <i>5__2; //Field offset: 0x40

		private KeyValuePair<string, object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public <GetExpandoEnumerator>d__51(int <>1__state) { }

		private bool MoveNext() { }

		private KeyValuePair<string, object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private readonly int _mask; //Field offset: 0x0
	private readonly Entry<TKey, TValue>[] _entries; //Field offset: 0x0

	internal TKey Item
	{
		 set { } //Length: 16
	}

	internal CacheDict`2(int size) { }

	internal void Add(TKey key, TValue value) { }

	private static int AlignSize(int size) { }

	internal void set_Item(TKey key, TValue value) { }

	internal bool TryGetValue(TKey key, out TValue value) { }

}

