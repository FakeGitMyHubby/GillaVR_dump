namespace PlayFab.DataModels;

public class AbortFileUploadsResponse : PlayFabResultCommon
{
	public EntityKey Entity; //Field offset: 0x20
	public int ProfileVersion; //Field offset: 0x28

	public AbortFileUploadsResponse() { }

}

