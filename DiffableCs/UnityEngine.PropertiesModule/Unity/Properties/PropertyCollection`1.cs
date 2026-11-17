namespace Unity.Properties;

[IsReadOnly]
public struct PropertyCollection`1 : T, IEqualityComparer<Type>
{
	[CompilerGenerated]
	private sealed class <GetPropertiesEnumerable>d__4 : T, IEqualityComparer<NetConnectionId>, T, IEqualityComparer<NetworkId>, T
	{
		private int <>1__state; //Field offset: 0x0
		private IProperty<KeyValuePair<TKey, TValue>> <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0

		private IProperty<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.Current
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
		public <GetPropertiesEnumerable>d__4(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<IProperty<KeyValuePair<TKey, TValue>>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.GetEnumerator() { }

		[DebuggerHidden]
		private IProperty<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private enum EnumeratorType : int
	{
		Empty = null,
		Enumerable = null,
		List = null,
		IndexedCollectionPropertyBag = null,
	}

	[CompilerGenerated]
	private static readonly PropertyCollection<TContainer> <Empty>k__BackingField; //Field offset: 0x0
	private readonly EnumeratorType<TContainer> m_Type; //Field offset: 0x0
	private readonly IEnumerable<IProperty<TContainer>> m_Enumerable; //Field offset: 0x0
	private readonly List<IProperty<TContainer>> m_Properties; //Field offset: 0x0
	private readonly IndexedCollectionPropertyBagEnumerable<TContainer> m_IndexedCollectionPropertyBag; //Field offset: 0x0

	public static PropertyCollection<TContainer> Empty
	{
		[CompilerGenerated]
		 get { } //Length: 64
	}

	public PropertyCollection`1(IEnumerable<IProperty<TContainer>> enumerable) { }

	public PropertyCollection`1(List<IProperty<TContainer>> properties) { }

	internal PropertyCollection`1(IndexedCollectionPropertyBagEnumerable<TContainer> enumerable) { }

	[CompilerGenerated]
	public static PropertyCollection<TContainer> get_Empty() { }

	public Enumerator<TContainer> GetEnumerator() { }

	private IEnumerator<IProperty<TContainer>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TContainer>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

