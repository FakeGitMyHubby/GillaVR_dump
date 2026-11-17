namespace PlayFab.EconomyModels;

public class GetInventoryOperationStatusRequest : PlayFabRequestCommon
{
	public string CollectionId; //Field offset: 0x18
	public Dictionary<string, string> CustomTags; //Field offset: 0x20
	public EntityKey Entity; //Field offset: 0x28
	public string OperationToken; //Field offset: 0x30

	public GetInventoryOperationStatusRequest() { }

}

