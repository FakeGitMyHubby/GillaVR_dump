namespace Unity.Properties;

public class IndexedCollectionPropertyBag`2 : PlayFabRequestEvent<GetAssetDownloadUrlRequest>, T, PlayFabRequestEvent<GetBuildAliasRequest>, T, PlayFabRequestEvent<GetBuildRequest>, T, PlayFabRequestEvent<GetCatalogConfigRequest>, T, PlayFabRequestEvent<GetContainerRegistryCredentialsRequest>, T, PlayFabRequestEvent<GetDraftItemRequest>
{
	private delegate SetClassValueAction
	{

		public SetClassValueAction(object object, nint method) { }

		public virtual void Invoke(TContainer container, TValue value) { }

	}

	private readonly ListElementProperty<TList, TElement> m_Property; //Field offset: 0x0

	public IndexedCollectionPropertyBag`2() { }

	public override PropertyCollection<TList> GetProperties() { }

	public override PropertyCollection<TList> GetProperties(ref TList container) { }

	protected virtual TList InstantiateWithCount(int count) { }

	public bool TryGetProperty(ref TList container, int index, out IProperty<TList> property) { }

	private void Unity.Properties.ICollectionPropertyBagAccept<TList>.Accept(ICollectionPropertyBagVisitor visitor, ref TList container) { }

	private TList Unity.Properties.IConstructorWithCount<TList>.InstantiateWithCount(int count) { }

	private int Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetCount(ref TList container) { }

	private IProperty<TList> Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetSharedProperty() { }

	private IndexedCollectionSharedPropertyState Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.GetSharedPropertyState() { }

	private void Unity.Properties.IIndexedCollectionPropertyBagEnumerator<TList>.SetSharedPropertyState(IndexedCollectionSharedPropertyState state) { }

	private void Unity.Properties.IListPropertyAccept<TList>.Accept(IListPropertyVisitor visitor, Property<TContainer, TList> property, ref TContainer container, ref TList list) { }

	private void Unity.Properties.IListPropertyBagAccept<TList>.Accept(IListPropertyBagVisitor visitor, ref TList list) { }

}

