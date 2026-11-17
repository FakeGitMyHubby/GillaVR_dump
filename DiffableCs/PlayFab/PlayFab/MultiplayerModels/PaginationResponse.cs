namespace PlayFab.MultiplayerModels;

public class PaginationResponse : PlayFabBaseModel
{
	public string ContinuationToken; //Field offset: 0x10
	public Nullable<uint> TotalMatchedLobbyCount; //Field offset: 0x18

	public PaginationResponse() { }

}

