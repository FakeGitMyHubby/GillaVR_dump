namespace System.Linq;

public class Lookup`2 : List<PassData>, T
{
	private sealed class <GetEnumerator>d__7 : T, List<OpenIdSubjectIdentifier>, T
	{
		private int <>1__state; //Field offset: 0x0
		private TSource <>2__current; //Field offset: 0x0
		public Grouping<TElement, TSource> <>4__this; //Field offset: 0x0
		private int <i>5__2; //Field offset: 0x0

		private TSource System.Collections.Generic.IEnumerator<TElement>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetEnumerator>d__7(int <>1__state) { }

		private bool MoveNext() { }

		private TSource System.Collections.Generic.IEnumerator<TElement>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	internal class Grouping : List<OpenXRFeature>, T, List<OrderedAssemblyList>, T, List<PSNAccountPlayFabIdPair>
	{
		private sealed class <>c
		{
			public static readonly <>c<TResult> <>9; //Field offset: 0x0
			public static Func<TResult, TResult> <>9__1_0; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal TResult <get_Instance>b__1_0(TResult x) { }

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

	internal static Lookup<TKey, TElement> Create(IEnumerable<TKey> source, Func<TKey, TKey> keySelector, Func<TKey, TElement> elementSelector, IEqualityComparer<TKey> comparer) { }

	public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator() { }

	internal Grouping<TKey, TElement> GetGrouping(TKey key, bool create) { }

	internal int InternalGetHashCode(TKey key) { }

	private void Resize() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

