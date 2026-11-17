namespace System.Resources;

internal class ResourceFallbackManager : T, T
{
	private sealed class Enumerator : T, TCollection, T
	{
		private ConditionalWeakTable<TKey, TValue> _table; //Field offset: 0x0
		private int _currentIndex; //Field offset: 0x0
		private KeyValuePair<TKey, TValue> _current; //Field offset: 0x0

		public KeyValuePair<TKey, TValue> Current
		{
			 get { } //Length: 36
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 80
		}

		public Enumerator(ConditionalWeakTable<TKey, TValue> table) { }

		public void Dispose() { }

		protected override void Finalize() { }

		public KeyValuePair<TKey, TValue> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private CultureInfo m_startingCulture; //Field offset: 0x10
	private CultureInfo m_neutralResourcesCulture; //Field offset: 0x18
	private bool m_useParents; //Field offset: 0x20

	internal ResourceFallbackManager(CultureInfo startingCulture, CultureInfo neutralResourcesCulture, bool useParents) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__5))]
	public IEnumerator<CultureInfo> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

