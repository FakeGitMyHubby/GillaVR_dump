namespace PlayFab.DataModels;

public class FinalizeFileUploadsRequest : PlayFabRequestCommon
{
	public Dictionary<string, string> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public List<string> FileNames; //Field offset: 0x28
	public int ProfileVersion; //Field offset: 0x30

	public FinalizeFileUploadsRequest() { }

}

