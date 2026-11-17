namespace PlayFab.DataModels;

public class GetObjectsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public Nullable<bool> EscapeObject; //Field offset: 0x28

	public GetObjectsRequest() { }

}

