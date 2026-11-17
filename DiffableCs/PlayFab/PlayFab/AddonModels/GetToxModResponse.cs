namespace PlayFab.AddonModels;

public class GetToxModResponse : PlayFabResultCommon
{
	public string AccountId; //Field offset: 0x20
	public string AccountKey; //Field offset: 0x28
	public bool Created; //Field offset: 0x30
	public bool Enabled; //Field offset: 0x31

	public GetToxModResponse() { }

}

