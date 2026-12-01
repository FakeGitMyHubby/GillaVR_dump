namespace Unity.Properties;

public struct PropertyCollection`1 : PlayFabRequestEvent<GetItemContainersRequest>, T
{
	private sealed class <GetPropertiesEnumerable>d__4 : PlayFabRequestEvent<GetFriendLeaderboardRequest>, T, PlayFabRequestEvent<GetFunctionRequest>, T, PlayFabRequestEvent<GetGlobalPolicyRequest>
	{
		private int <>1__state; //Field offset: 0x0
		private IProperty<KeyValuePair<TKey, TValue>> <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0

		private IProperty<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetPropertiesEnumerable>d__4(int <>1__state) { }

		private bool MoveNext() { }

		private IEnumerator<IProperty<KeyValuePair<TKey, TValue>>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.GetEnumerator() { }

		private IProperty<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<System.Collections.Generic.KeyValuePair<TKey,TValue>>>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private enum EnumeratorType : int
	{
		Empty = null,
		Enumerable = null,
		List = null,
		IndexedCollectionPropertyBag = null,
	}

	private static readonly PropertyCollection<TContainer> <Empty>k__BackingField; //Field offset: 0x0
	private readonly EnumeratorType<TContainer> m_Type; //Field offset: 0x0
	private readonly IEnumerable<IProperty<TContainer>> m_Enumerable; //Field offset: 0x0
	private readonly List<IProperty<TContainer>> m_Properties; //Field offset: 0x0
	private readonly IndexedCollectionPropertyBagEnumerable<TContainer> m_IndexedCollectionPropertyBag; //Field offset: 0x0

	public static PropertyCollection<TContainer> Empty
	{
		 get { } //Length: 64
	}

	public PropertyCollection`1(IEnumerable<IProperty<TContainer>> enumerable) { }

	public PropertyCollection`1(List<IProperty<TContainer>> properties) { }

	internal PropertyCollection`1(IndexedCollectionPropertyBagEnumerable<TContainer> enumerable) { }

	public static PropertyCollection<TContainer> get_Empty() { }

	public Enumerator<TContainer> GetEnumerator() { }

	private IEnumerator<IProperty<TContainer>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TContainer>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

