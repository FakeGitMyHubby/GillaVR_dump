namespace PlayFab.ClientModels;

public class GetCharacterDataRequest : PlayFabRequestCommon
{
	public string CharacterId; //Field offset: 0x18
	public Nullable<uint> IfChangedFromDataVersion; //Field offset: 0x20
	public List<string> Keys; //Field offset: 0x28
	public string PlayFabId; //Field offset: 0x30

	public GetCharacterDataRequest() { }

}

