namespace PlayFab.EconomyModels;

public class GetInventoryCollectionIdsResponse : PlayFabResultCommon
{
	public List<string> CollectionIds; //Field offset: 0x20
	public string ContinuationToken; //Field offset: 0x28

	public GetInventoryCollectionIdsResponse() { }

}

