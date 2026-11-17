namespace PlayFab.DataModels;

public class SetObjectsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public Nullable<int> ExpectedProfileVersion; //Field offset: 0x28
	public List<SetObject> Objects; //Field offset: 0x30

	public SetObjectsRequest() { }

}

