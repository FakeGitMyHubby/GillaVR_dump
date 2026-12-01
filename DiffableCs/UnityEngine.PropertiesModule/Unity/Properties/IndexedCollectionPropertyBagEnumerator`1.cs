namespace Unity.Properties;

internal struct IndexedCollectionPropertyBagEnumerator`1 : PlayFabRequestEvent<GetAdPlacementsRequest>, T, PlayFabRequestEvent<GetAppleRequest>
{
	private readonly IIndexedCollectionPropertyBagEnumerator<TValue> m_Impl; //Field offset: 0x0
	private readonly IndexedCollectionSharedPropertyState m_Previous; //Field offset: 0x0
	private TValue m_Container; //Field offset: 0x0
	private int m_Position; //Field offset: 0x0

	public IProperty<TValue> Current
	{
		 get { } //Length: 160
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 56
	}

	internal IndexedCollectionPropertyBagEnumerator`1(IIndexedCollectionPropertyBagEnumerator<TValue> impl, TValue container) { }

	public void Dispose() { }

	public IProperty<TValue> get_Current() { }

	public bool MoveNext() { }

	public void Reset() { }

	private object System.Collections.IEnumerator.get_Current() { }

}

