namespace PlayFab.CloudScriptModels;

public class ExecuteEntityCloudScriptRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public string FunctionName; //Field offset: 0x28
	public object FunctionParameter; //Field offset: 0x30
	public Nullable<bool> GeneratePlayStreamEvent; //Field offset: 0x38
	public Nullable<CloudScriptRevisionOption> RevisionSelection; //Field offset: 0x3C
	public Nullable<int> SpecificRevision; //Field offset: 0x44

	public ExecuteEntityCloudScriptRequest() { }

}

