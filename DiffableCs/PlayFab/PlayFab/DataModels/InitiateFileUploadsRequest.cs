namespace PlayFab.DataModels;

public class InitiateFileUploadsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public List<string> FileNames; //Field offset: 0x28
	public Nullable<int> ProfileVersion; //Field offset: 0x30

	public InitiateFileUploadsRequest() { }

}

