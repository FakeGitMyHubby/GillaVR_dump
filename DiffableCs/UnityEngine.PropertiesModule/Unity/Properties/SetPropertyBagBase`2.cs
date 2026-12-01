namespace Unity.Properties;

public class SetPropertyBagBase`2 : PlayFabRequestEvent<GetKongregateRequest>, T, PlayFabRequestEvent<GetKongregateRequest>, T, PlayFabRequestEvent<GetLeaderboardAroundEntityRequest>, T, PlayFabRequestEvent<GetLeaderboardAroundEntityRequest>
{
	public struct Enumerator : T, PlayFabRequestEvent<GetItemContainersRequest>, T
	{
		private readonly EnumeratorType<TContainer> m_Type; //Field offset: 0x0
		private IEnumerator<IProperty<TContainer>> m_Enumerator; //Field offset: 0x0
		private Enumerator<IProperty<TContainer>> m_Properties; //Field offset: 0x0
		private IndexedCollectionPropertyBagEnumerator<TContainer> m_IndexedCollectionPropertyBag; //Field offset: 0x0
		private IProperty<TContainer> <Current>k__BackingField; //Field offset: 0x0

		public IProperty<TContainer> Current
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 44
		}

		internal Enumerator(IEnumerator<IProperty<TContainer>> enumerator) { }

		internal Enumerator(Enumerator<IProperty<TContainer>> properties) { }

		internal Enumerator(IndexedCollectionPropertyBagEnumerator<TContainer> enumerator) { }

		public void Dispose() { }

		public IProperty<TContainer> get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private void set_Current(IProperty<TContainer> value) { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	private class SetElementProperty : PlayFabRequestEvent<GetItemModerationStateRequest>
	{
		internal TContainer m_Value; //Field offset: 0x0

		public override bool IsReadOnly
		{
			 get { } //Length: 8
		}

		public override string Name
		{
			 get { } //Length: 164
		}

		public object ObjectKey
		{
			 get { } //Length: 156
		}

		public SetElementProperty() { }

		public override bool get_IsReadOnly() { }

		public override string get_Name() { }

		public object get_ObjectKey() { }

		public override TContainer GetValue(ref TContainer container) { }

		public override void SetValue(ref TContainer container, TContainer value) { }

	}

	private readonly SetElementProperty<TSet, TElement> m_Property; //Field offset: 0x0

	public SetPropertyBagBase`2() { }

	public override PropertyCollection<TSet> GetProperties() { }

	public override PropertyCollection<TSet> GetProperties(ref TSet container) { }

	private IEnumerable<IProperty<TSet>> GetPropertiesEnumerable(TSet container) { }

	public bool TryGetProperty(ref TSet container, object key, out IProperty<TSet> property) { }

	private void Unity.Properties.ICollectionPropertyBagAccept<TSet>.Accept(ICollectionPropertyBagVisitor visitor, ref TSet container) { }

	private void Unity.Properties.ISetPropertyBagAccept<TSet>.Accept(ISetPropertyBagVisitor visitor, ref TSet container) { }

}

