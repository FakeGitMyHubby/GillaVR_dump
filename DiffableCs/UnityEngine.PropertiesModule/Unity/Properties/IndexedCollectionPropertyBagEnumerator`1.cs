namespace Unity.Properties;

internal struct IndexedCollectionPropertyBagEnumerator`1 : T, IEqualityComparer<TKey>, T
{
	private readonly IIndexedCollectionPropertyBagEnumerator<TContainer> m_Impl; //Field offset: 0x0
	private readonly IndexedCollectionSharedPropertyState m_Previous; //Field offset: 0x0
	private TContainer m_Container; //Field offset: 0x0
	private int m_Position; //Field offset: 0x0

	public IProperty<TContainer> Current
	{
		 get { } //Length: 160
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 56
	}

	internal IndexedCollectionPropertyBagEnumerator`1(IIndexedCollectionPropertyBagEnumerator<TContainer> impl, TContainer container) { }

	public void Dispose() { }

	public IProperty<TContainer> get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}

