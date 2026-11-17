namespace System.Linq;

[DefaultMember("Item")]
public class Lookup`2 : T, ICollection<T>
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__7 : ICollectionPropertyBagAccept<List<TElement>>, T, ICollectionPropertyBagAccept<TElement[]>
	{
		private int <>1__state; //Field offset: 0x0
		private TElement <>2__current; //Field offset: 0x0
		public Grouping<TKey, TElement> <>4__this; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0

		private TElement System.Collections.Generic.IEnumerator<TElement>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetEnumerator>d__7(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private TElement System.Collections.Generic.IEnumerator<TElement>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal class Grouping : T, ICollectionPropertyBag<TDictionary, KeyValuePair<TKey, TValue>>, T, ICollectionPropertyBag<TSet, TElement>, T
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<TElement> <>9; //Field offset: 0x0
			public static Func<TElement, TElement> <>9__1_0; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal TElement <get_Instance>b__1_0(TElement x) { }

		}

		internal TKey key; //Field offset: 0x0
		internal int hashCode; //Field offset: 0x0
		internal TElement[] elements; //Field offset: 0x0
		internal int count; //Field offset: 0x0
		internal Grouping<TKey, TElement> hashNext; //Field offset: 0x0
		internal Grouping<TKey, TElement> next; //Field offset: 0x0

		public TKey Key
		{
			 get { } //Length: 8
		}

		private int System.Collections.Generic.ICollection<TElement>.Count
		{
			 get { } //Length: 8
		}

		private bool System.Collections.Generic.ICollection<TElement>.IsReadOnly
		{
			 get { } //Length: 8
		}

		private TElement System.Collections.Generic.IList<TElement>.Item
		{
			 get { } //Length: 96
			 set { } //Length: 24
		}

		public Grouping() { }

		internal void Add(TElement element) { }

		public TKey get_Key() { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__7))]
		public IEnumerator<TElement> GetEnumerator() { }

		private void System.Collections.Generic.ICollection<TElement>.Add(TElement item) { }

		private void System.Collections.Generic.ICollection<TElement>.Clear() { }

		private bool System.Collections.Generic.ICollection<TElement>.Contains(TElement item) { }

		private void System.Collections.Generic.ICollection<TElement>.CopyTo(TElement[] array, int arrayIndex) { }

		private int System.Collections.Generic.ICollection<TElement>.get_Count() { }

		private bool System.Collections.Generic.ICollection<TElement>.get_IsReadOnly() { }

		private bool System.Collections.Generic.ICollection<TElement>.Remove(TElement item) { }

		private TElement System.Collections.Generic.IList<TElement>.get_Item(int index) { }

		private int System.Collections.Generic.IList<TElement>.IndexOf(TElement item) { }

		private void System.Collections.Generic.IList<TElement>.Insert(int index, TElement item) { }

		private void System.Collections.Generic.IList<TElement>.RemoveAt(int index) { }

		private void System.Collections.Generic.IList<TElement>.set_Item(int index, TElement value) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private IEqualityComparer<TKey> comparer; //Field offset: 0x0
	private Grouping<TKey, TElement>[] groupings; //Field offset: 0x0
	private Grouping<TKey, TElement> lastGrouping; //Field offset: 0x0
	private int count; //Field offset: 0x0

	private Lookup`2(IEqualityComparer<TKey> comparer) { }

	internal static Lookup<TKey, TElement> Create(IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__12))]
	public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() { }

	internal Grouping<TKey, TElement> GetGrouping(TKey key, bool create) { }

	internal int InternalGetHashCode(TKey key) { }

	private void Resize() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

