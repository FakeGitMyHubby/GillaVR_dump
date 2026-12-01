namespace System.Linq;

internal class Set`1
{
	private sealed class <GetEnumerator>d__12 : T, List<ParticleSystemVertexStream>, T
	{
		private int <>1__state; //Field offset: 0x0
		private IGrouping<TKey, TElement> <>2__current; //Field offset: 0x0
		public Lookup<TKey, TElement> <>4__this; //Field offset: 0x0
		private Grouping<TKey, TElement> <g>5__2; //Field offset: 0x0

		private IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetEnumerator>d__12(int <>1__state) { }

		private bool MoveNext() { }

		private IGrouping<TKey, TElement> System.Collections.Generic.IEnumerator<System.Linq.IGrouping<TKey,TElement>>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private int[] buckets; //Field offset: 0x0
	private Slot<TElement>[] slots; //Field offset: 0x0
	private int count; //Field offset: 0x0
	private int freeList; //Field offset: 0x0
	private IEqualityComparer<TElement> comparer; //Field offset: 0x0

	public Set`1(IEqualityComparer<TElement> comparer) { }

	public bool Add(TElement value) { }

	private bool Find(TElement value, bool add) { }

	internal int InternalGetHashCode(TElement value) { }

	private void Resize() { }

}

