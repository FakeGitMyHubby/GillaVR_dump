namespace PlayFab.EconomyModels;

public class GetInventoryCollectionIdsRequest : PlayFabRequestCommon
{
	public string ContinuationToken; //Field offset: 0x18
	public int Count; //Field offset: 0x20
	public Dictionary<string, string> CustomTags; //Field offset: 0x28
	public EntityKey Entity; //Field offset: 0x30

	public GetInventoryCollectionIdsRequest() { }

}

