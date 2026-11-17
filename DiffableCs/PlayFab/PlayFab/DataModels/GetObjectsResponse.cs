namespace PlayFab.DataModels;

public class GetObjectsResponse : PlayFabResultCommon
{
	public EntityKey Entity; //Field offset: 0x20
	public Dictionary<string, ObjectResult> Objects; //Field offset: 0x28
	public int ProfileVersion; //Field offset: 0x30

	public GetObjectsResponse() { }

}

