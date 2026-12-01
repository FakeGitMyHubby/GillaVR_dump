namespace Unity.Properties;

public class KeyValueCollectionPropertyBag`3 : T, PlayFabRequestEvent<GetEntityLeaderboardRequest>, T, PlayFabRequestEvent<GetEntityProfilesRequest>, T, PlayFabRequestEvent<GetEntityTokenRequest>, T
{
	private class Enumerator : PlayFabRequestEvent<GetDraftItemsRequest>, T, PlayFabRequestEvent<GetEntityItemReviewRequest>
	{
		private readonly TKey m_Dictionary; //Field offset: 0x0
		private readonly KeyValuePairProperty<TKey, TValue, TDictionary> m_Property; //Field offset: 0x0
		private readonly TValue m_Previous; //Field offset: 0x0
		private readonly List<TValue> m_Keys; //Field offset: 0x0
		private int m_Position; //Field offset: 0x0

		public IProperty<TKey> Current
		{
			 get { } //Length: 40
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 20
		}

		public Enumerator(TKey dictionary, KeyValuePairProperty<TKey, TValue, TDictionary> property) { }

		public void Dispose() { }

		public IProperty<TKey> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private class KeyValuePairProperty : T
	{
		private TElement <Key>k__BackingField; //Field offset: 0x0

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public TElement Key
		{
			 get { } //Length: 64
			internal set { } //Length: 176
		}

		public override string Name
		{
			 get { } //Length: 276
		}

		public object ObjectKey
		{
			 get { } //Length: 160
		}

		public KeyValuePairProperty() { }

		public override bool get_IsReadOnly() { }

		public TElement get_Key() { }

		public override string get_Name() { }

		public object get_ObjectKey() { }

		public override KeyValuePair<TElement, TDictionary> GetValue(ref TList container) { }

		internal void set_Key(TElement value) { }

		public override void SetValue(ref TList container, KeyValuePair<TElement, TDictionary> value) { }

	}

	private readonly KeyValuePairProperty<TKey, TValue, TDictionary> m_KeyValuePairProperty; //Field offset: 0x0

	public KeyValueCollectionPropertyBag`3() { }

	public override PropertyCollection<TKey> GetProperties() { }

	public override PropertyCollection<TKey> GetProperties(ref TKey container) { }

	private void Unity.Properties.ICollectionPropertyBagAccept<TDictionary>.Accept(ICollectionPropertyBagVisitor visitor, ref TKey container) { }

	private void Unity.Properties.IDictionaryPropertyBagAccept<TDictionary>.Accept(IDictionaryPropertyBagVisitor visitor, ref TKey container) { }

	private bool Unity.Properties.IKeyedProperties<TDictionary,System.Object>.TryGetProperty(ref TKey container, object key, out IProperty<TKey> property) { }

}

